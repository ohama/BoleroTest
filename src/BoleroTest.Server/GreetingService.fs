namespace BoleroTest.Server

open Bolero.Remoting.Server
open BoleroTest

type GreetingService(ctx: IRemoteContext) =
    inherit RemoteHandler<Client.Main.GreetingService>()

    override this.Handler =
        {
            processGreeting = fun req -> async {
                let greeting = sprintf "Hello, %s!" req.name
                let length = req.message.Length
                return { greeting = greeting; messageLength = length }
            }
        }
