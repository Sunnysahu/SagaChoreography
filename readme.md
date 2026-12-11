Install Packages

`
$Services = @("Ordering", "Inventory", "Payment", "Shipping")

foreach ($Service in $Services) {

    Write-Host "Installing packages in $Service..." -ForegroundColor Cyan

    dotnet add "$Service\$Service.csproj" package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.15

    dotnet add "$Service\$Service.csproj" package MassTransit.RabbitMQ --version 8.5.12

    dotnet add "$Service\$Service.csproj" package MassTransit.EntityFrameworkCore --version 8.5.12

    if ($LASTEXITCODE -ne 0) {
        throw "Package installation failed in $Service"
    }
}
`