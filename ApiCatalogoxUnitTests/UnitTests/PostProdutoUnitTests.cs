using ApiCatalago.Controllers;
using ApiCatalago.DTO;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApiCatalogoxUnitTests.UnitTests
{
    public class PostProdutoUnitTests:IClassFixture<ProdutosUnitTestsController>
    {
        private readonly ProdutosController _controller;

        public PostProdutoUnitTests(ProdutosUnitTestsController controller)
        {
            _controller = new ProdutosController(NullLogger<ProdutosController>.Instance, controller.repository, controller.mapper)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext()
                }
            };

        }

        [Fact]
        public async Task Produto_Return_CreatedStatusCode()
        {
            //arrange
            var novoProdutoDto = new ProdutoDTO
            {
                Id = 164,
                Nome = "Teste Integrado",
                Descricao = "Lorem ipsum sit un dolor amet...",
                Preco = 123.45m,
                ImagemUrl = "imagen.jpg",
                CategoriaId = 3
            };

            //act

            var data = await _controller.Post(novoProdutoDto);

            //Assert

            var createdResult = data.Result.Should().BeOfType<CreatedAtRouteResult>().Subject.StatusCode.Should().Be(201);

        }

        [Fact]
        public async Task Produto_Return_BadRequest()
        {
            //arrange

            ProdutoDTO prodDto = null;
            
            //act
            var data = await _controller.Post(prodDto);

            // Assert

            var badRequestResult = data.Result.Should().BeOfType<BadRequestResult>().Subject.StatusCode.Should().Be(400);
        } 
    }
}
