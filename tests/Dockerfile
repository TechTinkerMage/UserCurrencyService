FROM mcr.microsoft.com/dotnet/sdk:8.0
WORKDIR /src

COPY src/Shared/Shared.csproj src/Shared/
COPY src/UserService/UserService.Domain/UserService.Domain.csproj src/UserService/UserService.Domain/
COPY src/UserService/UserService.Application/UserService.Application.csproj src/UserService/UserService.Application/
COPY src/FinanceService/FinanceService.Domain/FinanceService.Domain.csproj src/FinanceService/FinanceService.Domain/
COPY src/FinanceService/FinanceService.Application/FinanceService.Application.csproj src/FinanceService/FinanceService.Application/
COPY tests/UserService.UnitTests/UserService.UnitTests.csproj tests/UserService.UnitTests/
COPY tests/FinanceService.UnitTests/FinanceService.UnitTests.csproj tests/FinanceService.UnitTests/
RUN dotnet restore tests/UserService.UnitTests/UserService.UnitTests.csproj
RUN dotnet restore tests/FinanceService.UnitTests/FinanceService.UnitTests.csproj

COPY src/Shared/ src/Shared/
COPY src/UserService/UserService.Domain/ src/UserService/UserService.Domain/
COPY src/UserService/UserService.Application/ src/UserService/UserService.Application/
COPY src/FinanceService/FinanceService.Domain/ src/FinanceService/FinanceService.Domain/
COPY src/FinanceService/FinanceService.Application/ src/FinanceService/FinanceService.Application/
COPY tests/ tests/

ENTRYPOINT ["dotnet", "test", "tests/", "--logger:console;verbosity=detailed"]
