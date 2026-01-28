module BoleroTest.Server.Program

open Microsoft.AspNetCore
open Microsoft.AspNetCore.Authentication.Cookies
open Microsoft.AspNetCore.Builder
open Microsoft.AspNetCore.Hosting
open Microsoft.Extensions.DependencyInjection
open Microsoft.Extensions.Hosting
open Bolero
open Bolero.Remoting.Server
open Bolero.Server
open BoleroTest

[<EntryPoint>]
let main args =
    let builder = WebApplication.CreateBuilder(args)

    builder.Services.AddRazorComponents()
        .AddInteractiveServerComponents()
        .AddInteractiveWebAssemblyComponents()
    |> ignore
    builder.Services.AddAuthorization()
        .AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
        .AddCookie()
    |> ignore
    builder.Services.AddBoleroRemoting<BookService>() |> ignore
    builder.Services.AddBoleroRemoting<GreetingService>() |> ignore
    builder.Services.AddBoleroComponents() |> ignore

    let app = builder.Build()

    app
        .UseBlazorFrameworkFiles()
        .UseStaticFiles()
        .UseAuthentication()
        .UseRouting()
        .UseAuthorization()
        .UseAntiforgery()
    |> ignore

    app.MapBoleroRemoting() |> ignore
    app.MapRazorComponents<Index.Page>()
        .AddInteractiveServerRenderMode()
        .AddInteractiveWebAssemblyRenderMode()
        .AddAdditionalAssemblies(typeof<Client.Main.MyApp>.Assembly)
    |> ignore

    app.Run()
    0
