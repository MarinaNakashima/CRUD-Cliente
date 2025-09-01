# Etapa 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /app

# Copia a solução e os projetos
COPY *.sln ./
COPY MN_Clientes_API ./MN_Clientes_API
COPY MN_Cliente.Application ./MN_Cliente.Application
COPY MN_Clientes.Domain ./MN_Clientes.Domain
COPY MN_Clientes_Infra ./MN_Clientes_Infra
COPY MN_Clientes_IOC ./MN_Clientes_IOC
COPY MN_Clientes_APITests ./MN_Clientes_APITests

# Restaura dependências
RUN dotnet restore

# Copia todo o código
COPY . .

# Build e publish da API
RUN dotnet publish MN_Clientes_API/MN_Clientes_API.csproj -c Release -o /app/out

# Etapa 2: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Cria pasta para o certificado
RUN mkdir /https

# Copia os arquivos publicados
COPY --from=build /app/out ./

# Copia o certificado HTTPS gerado localmente
COPY aspnetapp.pfx /https/aspnetapp.pfx

# Configuração de portas e URLs
EXPOSE 5000
EXPOSE 5001
ENV ASPNETCORE_URLS="https://+:5001;http://+:5000"
ENV DOTNET_RUNNING_IN_CONTAINER=true
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false

# Configuração do certificado HTTPS
ARG CERT_PASSWORD
ENV ASPNETCORE_Kestrel__Certificates__Default__Path=/https/aspnetapp.pfx
ENV ASPNETCORE_Kestrel__Certificates__Default__Password=$CERT_PASSWORD

# Comando para rodar a API
ENTRYPOINT ["dotnet", "MN_Clientes_API.dll"]
