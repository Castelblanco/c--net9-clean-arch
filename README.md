# .NET 9 Clear Arch Example

## Install dotnet

Use this link for install dotnet
<https://dotnet.microsoft.com/en-us/download>

## Variables Environment

Create file .env file e.g.: (.env.dev), write the variables, example in .env.example.

Define environment run in file .env:

```env
DOTNET_ENVIRONMENT = dev
```

## Run Server

Execute this command for install dependencies

```sh
dotnet restore
```

And execute this command for run the server

```sh
dotnet run
```

Or

```sh
dotnet watch run
```

## Debugger Config

Configure debugger in vscode installing this extension:
<https://marketplace.visualstudio.com/items?itemName=ms-dotnettools.csdevkit>
