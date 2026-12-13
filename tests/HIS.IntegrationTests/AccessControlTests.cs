using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using HIS.Contracts.Querying;
using HIS.Identity.Contracts.SystemUsers;
using HIS.Infrastructure.Common.Persistence;
using HIS.Organization.Contracts.Departments;
using HIS.Organization.Contracts.HospitalBranches;
using HIS.Organization.Contracts.UserBranches;
using HIS.Scheduling.Contracts.Appointments;
using HIS.Scheduling.Domain;
using HIS.Security.Contracts;
using HIS.Security.Contracts.Roles;
using Microsoft.Extensions.DependencyInjection;

namespace HIS.IntegrationTests;

public class AccessControlTests : IAsyncLifetime
{
    private readonly HisApiFactory _factory = new();
    private HttpClient _admin = null!;

    public async Task InitializeAsync() => _admin = _factory.CreateClient(await _factory.RegisterAdminAsync());

    public Task DisposeAsync() => _factory.DisposeAsync().AsTask();

    [Fact]
    public async Task Default_Receptionist_Can_See_Patients_But_Not_Roles()
    {
        var (client, _) = await SignInAsync("reception", HisApiFactory.ReceptionistRoleId);

        (await client.GetAsync("/api/Patient")).StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.GetAsync("/api/Role")).StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Permission_Changes_Apply_Without_Signing_In_Again()
    {
        var (client, user) = await SignInAsync("reception", HisApiFactory.ReceptionistRoleId);

        await PutAsync(_admin, $"/api/security/users/{user.Oid}/permissions", new ReplaceUserPermissionsRequest(
            [new(Permissions.PatientsView, "Deny", null, null), new(Permissions.RolesView, "Allow", null, null)]));

        (await client.GetAsync("/api/Patient")).StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await client.GetAsync("/api/Role")).StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task User_Managers_Cannot_Gain_More_Access_Than_They_Have()
    {
        var role = await CreateRoleAsync("User Manager",
            [Permissions.UsersCreate, Permissions.UsersUpdate, Permissions.UsersResetPassword, Permissions.RolesAssignPermissions]);
        var (manager, _) = await SignInAsync("manager", role.Oid);
        var admins = await HisApiFactory.ReadAsync<List<SystemUserDto>>(await _admin.GetAsync("/api/SystemUser"));
        var admin = admins.Single(user => user.Username == "admin");

        var createAdmin = await manager.PostAsJsonAsync("/api/SystemUser", HisApiFactory.NewAccount("backdoor", HisApiFactory.AdminRoleId));
        var resetAdmin = await manager.PostAsJsonAsync(
            $"/api/SystemUser/{admin.Oid}/reset-password", new { newPassword = "N3w-Passw0rd!" });
        var extendRole = await manager.PutAsJsonAsync($"/api/security/roles/{role.Oid}/permissions",
            new ReplaceRolePermissionsRequest([Permissions.UsersCreate, Permissions.PatientsDelete]));

        createAdmin.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        resetAdmin.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        extendRole.StatusCode.Should().Be(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Users_Without_All_Branches_Work_Only_In_Their_Own()
    {
        var mine = await CreateBranchAsync("B1");
        var other = await CreateBranchAsync("B2");
        var role = await CreateRoleAsync("Branch Desk",
            [Permissions.AppointmentsView, Permissions.AppointmentsCancel, Permissions.DepartmentsView, Permissions.DepartmentsManage]);
        var (client, user) = await SignInAsync("desk", role.Oid);
        await PutAsync(_admin, $"/api/v1/users/{user.Oid}/branches", new ReplaceUserBranchesRequest([mine], mine));
        var otherAppointment = await AddAppointmentAsync(other);

        var branches = await HisApiFactory.ReadAsync<UserBranchesDto>(await client.GetAsync("/api/v1/me/branches"));
        var foreignDepartment = await client.PostAsJsonAsync("/api/v1/departments",
            new SaveDepartmentRequest(other, null, "ER", "Emergency", "الطوارئ", "Emergency"));
        var ownDepartment = await client.PostAsJsonAsync("/api/v1/departments",
            new SaveDepartmentRequest(mine, null, "ER", "Emergency", "الطوارئ", "Emergency"));

        branches.AllBranches.Should().BeFalse();
        branches.Branches.Should().ContainSingle(branch => branch.BranchId == mine && branch.IsDefault);
        foreignDepartment.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        ownDepartment.StatusCode.Should().Be(HttpStatusCode.OK);
        (await client.GetAsync($"/api/Appointment/{otherAppointment}")).StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await client.PostAsync($"/api/Appointment/{otherAppointment}/cancel", null)).StatusCode.Should().Be(HttpStatusCode.Forbidden);
        (await HisApiFactory.ReadAsync<List<AppointmentDto>>(await client.GetAsync("/api/Appointment"))).Should().BeEmpty();
    }

    [Fact]
    public async Task Departments_Cannot_Form_A_Loop()
    {
        var branch = await CreateBranchAsync("B1");
        var parent = await SaveDepartmentAsync(null, new(branch, null, "IM", "Internal medicine", "الباطنة", "Inpatient"));
        var child = await SaveDepartmentAsync(null, new(branch, parent.Id, "IM-W1", "Ward 1", "جناح 1", "Inpatient"));

        var response = await _admin.PutAsJsonAsync($"/api/v1/departments/{parent.Id}",
            new SaveDepartmentRequest(branch, child.Id, "IM", "Internal medicine", "الباطنة", "Inpatient"));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var page = await HisApiFactory.ReadAsync<PagedResult<DepartmentDto>>(
            await _admin.GetAsync($"/api/v1/departments?branchId={branch}&pageSize=1"));
        page.TotalRecords.Should().Be(2);
        page.Data.Should().ContainSingle();
    }

    private async Task<(HttpClient Client, SystemUserDto User)> SignInAsync(string username, Guid roleId)
    {
        var user = await HisApiFactory.ReadAsync<SystemUserDto>(
            await _admin.PostAsJsonAsync("/api/SystemUser", HisApiFactory.NewAccount(username, roleId)));
        return (_factory.CreateClient(await _factory.LoginAsync(username)), user);
    }

    private async Task<RoleDto> CreateRoleAsync(string name, string[] permissions)
    {
        var role = await HisApiFactory.ReadAsync<RoleDto>(await _admin.PostAsJsonAsync("/api/Role", new { name }));
        await PutAsync(_admin, $"/api/security/roles/{role.Oid}/permissions", new ReplaceRolePermissionsRequest(permissions));
        return role;
    }

    private async Task<Guid> CreateBranchAsync(string code) =>
        (await HisApiFactory.ReadAsync<HospitalBranchDto>(
            await _admin.PostAsJsonAsync("/api/HospitalBranch", new { code, name = code }))).Oid;

    private async Task<DepartmentDto> SaveDepartmentAsync(Guid? id, SaveDepartmentRequest request) =>
        await HisApiFactory.ReadAsync<DepartmentDto>(id is null
            ? await _admin.PostAsJsonAsync("/api/v1/departments", request)
            : await _admin.PutAsJsonAsync($"/api/v1/departments/{id}", request));

    /// <summary>Written directly: creating one through the API needs a patient and a doctor that do not matter here.</summary>
    private async Task<Guid> AddAppointmentAsync(Guid branchId)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HISDbContext>();
        var patient = new Patients.Domain.Patient { BranchId = branchId, MRN = "T1" };
        var user = new Identity.Domain.SystemUser { Username = "doctor", RoleId = HisApiFactory.AdminRoleId };
        var doctor = new Practitioners.Domain.Doctor { UserId = user.Oid };
        var appointment = new Appointment { PatientId = patient.Oid, DoctorId = doctor.Oid, BranchId = branchId, AppointmentDate = DateTime.UtcNow };
        db.AddRange(patient, user, doctor, appointment);
        await db.SaveChangesAsync();
        return appointment.Oid;
    }

    private static async Task PutAsync<T>(HttpClient client, string url, T body)
    {
        var response = await client.PutAsJsonAsync(url, body);
        Assert.True(response.IsSuccessStatusCode, $"{url}: {await response.Content.ReadAsStringAsync()}");
    }
}
