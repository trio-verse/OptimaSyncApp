Using Developer Powershell in visual studio you can generate the JWT Secret Key with this command

[Convert]::ToBase64String((1..64 | ForEach-Object { [byte](Get-Random -Maximum 256) }))
