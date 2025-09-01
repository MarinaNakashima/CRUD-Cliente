using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using MN_Clientes_API;
using MN_Clientes_Domain.Dtos.ClienteDtos;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace MN_Clientes_Tests
{
    public class TesteIntegracaoController : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly HttpClient _client;

        public TesteIntegracaoController(WebApplicationFactory<Program> factory)
        {
            _client = factory.CreateClient();
        }

        // Teste de Integração BuscarPorId
        [Fact]
        public async Task IdClienteExists()
        {
            // Arrange
            var idExiste = Guid.Parse("AA111085-9491-48DA-A740-61BEE64E94F4"); // Substituir por um Id que existe no banco

            // Act
            var response = await _client.GetAsync($"/api/Cliente/BuscarPorId/{idExiste}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            content.Should().NotBeNullOrEmpty();

            var cliente = JsonConvert.DeserializeObject<ListarPorIDClienteDto>(content);
            cliente.Should().NotBeNull();
            cliente.Id.Should().Be(idExiste);
        }

        // Teste de Integração Registrar
        [Fact]
        public async Task CadastroValid()
        {
            // Arrange
            var novoCliente = new CriarClienteDto
            {
                Nome = "ClienteTeste",
                CPF = "12938640056",
                Email = "teste@email.com",
                Endereco = "Rua Teste, 123"
            };

            // Act
            var response = await _client.PostAsJsonAsync("/api/Cliente/Registrar", novoCliente);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var content = await response.Content.ReadAsStringAsync();
            content.Should().NotBeNullOrWhiteSpace();

            Guid.TryParse(content, out var guid).Should().BeTrue();
        }

        // Teste de Integração Listar
        [Fact]
        public async Task GetAllValid()
        {
            // Act
            var response = await _client.GetAsync("/api/Cliente/Listar");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var clientes = await response.Content.ReadFromJsonAsync<IEnumerable<ListarClienteDto>>();
            clientes.Should().NotBeNull();
            clientes.Should().HaveCountGreaterThan(0);
        }

        // Teste de Integração Atualizar
        [Fact]
        public async Task UpdateValid()
        {
            // Arrange
            var clienteExistente = new AtualizarClienteDto
            {
                Id = Guid.Parse("32847B97-2669-4E73-B4A0-C064F5AACA9B"), // Substituir por um Id que existe no banco
                Nome = "Cliente Update",
                CPF = "40120890054",
                Email = "update@email.com",
                Endereco = "Rua Update"
            };

            // Act
            var response = await _client.PutAsJsonAsync("/api/Cliente/Atualizar", clienteExistente);

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.OK);

            var clienteAtualizado = await response.Content.ReadFromJsonAsync<AtualizarClienteDto>();
            clienteAtualizado.Should().NotBeNull();
            clienteAtualizado.Id.Should().Be(clienteExistente.Id);
            clienteAtualizado.Nome.Should().Be(clienteExistente.Nome);
            clienteAtualizado.CPF.Should().Be(clienteExistente.CPF);
            clienteAtualizado.Email.Should().Be(clienteExistente.Email);
            clienteAtualizado.Endereco.Should().Be(clienteExistente.Endereco);
        }

        // Teste de Integração Delete
        [Fact]
        public async Task DeleteValid()
        {
            // Arrange
            var idExiste = Guid.Parse("C2B52411-CCE0-418F-BE98-FECB33B7A6A0"); // Substituir por um Id que existe no banco

            // Act
            var response = await _client.DeleteAsync($"/api/Cliente/Deletar/{idExiste}");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        }
    }
}
