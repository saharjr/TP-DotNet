using EmployeeManagement.Web;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Service Employee
builder.Services.AddHttpClient<IEmployeeService, EmployeeService>(
    client =>
    {
        client.BaseAddress = new Uri("https://localhost:7106/");
    });

// Service Department
builder.Services.AddHttpClient<IDepartmentService, DepartmentService>(
    client =>
    {
        client.BaseAddress = new Uri("https://localhost:7106/");
    });

await builder.Build().RunAsync();