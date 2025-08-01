using JavaScriptEngineSwitcher.Extensions.MsDependencyInjection;
using JavaScriptEngineSwitcher.V8;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Serialization;
using React.AspNet;
using React.Core;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddRazorPages(options =>
{
	options.Conventions.AddPageRoute("/Account/Login", "/login");
});
builder.Services.AddReact();
builder.Services
	.AddJsEngineSwitcher(options => options.DefaultEngineName = V8JsEngine.EngineName)
	.AddV8();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
	app.UseExceptionHandler("/Error");
	// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
	app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseReact(config =>
{
	config
		.SetLoadBabel(false)
		.SetLoadReact(false)
		.SetReactVersion(ReactVersions.React19)
		.AddScriptWithoutTransform("~/dist/server.js")
		.SetReuseJavaScriptEngines(true)
		.SetJsonSerializerSettings(new JsonSerializerSettings
		{
			StringEscapeHandling = StringEscapeHandling.EscapeHtml,
			ContractResolver = new CamelCasePropertyNamesContractResolver(),
			Converters = new List<JsonConverter>() { new StringEnumConverter() }
		});
});

app.UseRouting();

app.UseAuthorization();

app.MapRazorPages();

app.Run();
