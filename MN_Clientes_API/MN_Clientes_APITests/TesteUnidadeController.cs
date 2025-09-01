using Microsoft.AspNetCore.Mvc;
using MN_Clientes_API.Controllers;
using MN_Clientes_Application.Cliente.Interfaces;
using MN_Clientes_Domain.Dtos.ClienteDtos;
using Moq;

namespace MN_Clientes_Tests
{
    public class TesteUnidadeController
    {

        private readonly Mock<IClienteService> _clienteServiceMock;
        private readonly ClienteController _controller;

        public TesteUnidadeController()
        {
            _clienteServiceMock = new Mock<IClienteService>();
            _controller = new ClienteController(_clienteServiceMock.Object);
        }

        // Teste de Unidade do BuscarPorId
        [Fact]
        public async Task ClienteExists()
        {
            // Arrange
            var clienteId = Guid.NewGuid();
            var clienteDto = new ListarPorIDClienteDto
            {
                Id = clienteId,
                Nome = "ClienteTeste",
                CPF = "31482203073",
                Email = "cliente@email.com",
                Endereco = "Rua Flores",
                CreateDate = DateTime.Now
            };

            _clienteServiceMock.Setup(s => s.BuscarPorId(clienteId))
                       .ReturnsAsync(clienteDto);

            // Act
            var result = await _controller.BuscarPorId(clienteId);

            // Assert
            var okResult = result as OkObjectResult; 
            Assert.NotNull(okResult);                

            var clienteResult = okResult.Value as ListarPorIDClienteDto;
            Assert.NotNull(clienteResult);          

            Assert.Equal(clienteId, clienteResult.Id);
            Assert.Equal("ClienteTeste", clienteResult.Nome);
            Assert.Equal("31482203073", clienteResult.CPF);
            Assert.Equal("cliente@email.com", clienteResult.Email);
            Assert.Equal("Rua Flores", clienteResult.Endereco);
        }

        // Teste de Unidade do Registrar
        [Fact]
        public async Task CadastroValid()
        {
            // Arrange
            var novoCliente = new CriarClienteDto
            {
                Nome = "ClienteA",
                CPF = "20691430071",
                Email = "clienteA@email.com",
                Endereco = "Rua 1"
            };

            var idGerado = Guid.NewGuid().ToString();

            _clienteServiceMock
                .Setup(s => s.RegisterAsync(novoCliente))
                .ReturnsAsync(idGerado);

            // Act
            var result = await _controller.Registrar(novoCliente);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var idResult = Assert.IsType<string>(okResult.Value);

            Assert.Equal(idGerado, idResult);
        }

        // Teste de Unidade do Listar
        [Fact]
        public async Task ListarValid()
        {
            // Arrange
            var clientes = new List<ListarClienteDto>
            {
                new ListarClienteDto
                {
                    Id = Guid.NewGuid(),
                    Nome = "Ana",
                    CPF = "12345678900",
                    Email = "ana@email.com",
                    Endereco = "Rua A",
                    CreateDate = DateTime.UtcNow
                },
                new ListarClienteDto
                {
                    Id = Guid.NewGuid(),
                    Nome = "Gil",
                    CPF = "98765432100",
                    Email = "gil@email.com",
                    Endereco = "Rua B",
                    CreateDate = DateTime.UtcNow
                }
            };

            _clienteServiceMock.Setup(s => s.Listar()).ReturnsAsync(clientes);

            // Act
            var result = await _controller.Listar();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnValue = Assert.IsAssignableFrom<IEnumerable<ListarClienteDto>>(okResult.Value);
            Assert.Equal(2, ((List<ListarClienteDto>)returnValue).Count);
        }

        // Teste de Unidade do Atualizar
        [Fact]
        public async Task AtualizarValid()
        {
            // Arrange
            var clienteAtualizar = new AtualizarClienteDto
            {
                Id = Guid.NewGuid(),
                Nome = "ClienteTeste",
                CPF = "54063413080",
                Email = "teste@email.com",
                Endereco = "Rua A"
            };

            _clienteServiceMock.Setup(s => s.AtualizarAsync(It.IsAny<AtualizarClienteDto>()))
                        .ReturnsAsync(clienteAtualizar);

            // Act
            var result = await _controller.Atualizar(clienteAtualizar);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var retorno = Assert.IsType<AtualizarClienteDto>(okResult.Value);
            Assert.Equal(clienteAtualizar.Id, retorno.Id);
            Assert.Equal(clienteAtualizar.Nome, retorno.Nome);
            Assert.Equal(clienteAtualizar.CPF, retorno.CPF);
            Assert.Equal(clienteAtualizar.Email, retorno.Email);
            Assert.Equal(clienteAtualizar.Endereco, retorno.Endereco);
        }

        // Teste de Unidade do Deletar
        [Fact]
        public async Task DeletarValid()
        {
            // Arrange
            var clienteId = Guid.NewGuid();
            _clienteServiceMock.Setup(s => s.DeleteAsync(clienteId)).ReturnsAsync(true);

            // Act
            var result = await _controller.Deletar(clienteId);

            // Assert
            var actionResult = Assert.IsType<NoContentResult>(result);
            Assert.Equal(204, actionResult.StatusCode);
            _clienteServiceMock.Verify(s => s.DeleteAsync(clienteId), Times.Once);
        }
    }
}