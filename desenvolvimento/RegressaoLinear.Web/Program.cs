using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using RegressaoLinear.Web.Componentes;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<GraficoInterativoSvg>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

await builder.Build().RunAsync();
