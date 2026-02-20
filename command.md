  docker run -d \
  --name sqlserver \
  -e "ACCEPT_EULA=Y" \
  -e "MSSQL_SA_PASSWORD=Str0ngPassw0rd1@" \
  -p 1433:1433 \
  -v sqlserver_data:/var/opt/mssql \
  mcr.microsoft.com/mssql/server:2022-latest



  docker cp /Users/edubanc/Documents/dev/dotNet/Dvd.Rental.Api/Chinook_SqlServer.sql sqlserver:/tmp/Chinook_SqlServer.sql
docker exec sqlserver sqlcmd -S localhost -U sa -P 'YourStrong@Passw0rd' -d master -i /tmp/Chinook_SqlServer.sql

scaffold the db here
dotnet ef dbcontext scaffold "Server=localhost,1433;Database=Chinook;User Id=sa;Password=Str0ngPassw0rd1@;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -o Models -c ChinookContext --force


dotnet ef dbcontext scaffold "Host=localhost;Port=5432;Database=chinook;Username=postgres;Password=123456" Npgsql.EntityFrameworkCore.PostgreSQL -o Models -c ChinookContext --force