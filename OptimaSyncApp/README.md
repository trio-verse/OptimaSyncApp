Using Developer Powershell in visual studio you can generate the JWT Secret Key with this command

[Convert]::ToBase64String((1..64 | ForEach-Object { [byte](Get-Random -Maximum 256) }))


PS D:\Repo\OptimaSyncApp> git checkout -b feature/authentication
PS D:\Repo\OptimaSyncApp> git add .
PS D:\Repo\OptimaSyncApp> git commit -m "OPT-9 Create authentication with email and otp #OPT-9 Done"