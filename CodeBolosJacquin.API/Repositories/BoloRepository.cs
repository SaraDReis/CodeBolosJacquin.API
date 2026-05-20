using CodeBolosJacquin.API.Context;
using CodeBolosJacquin.API.Domains;
using CodeBolosJacquin.API.Interfaces;
using CodeBolosJacquin.API.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CodeBolosJacquin.API.Repositories
{
    public class BoloRepository : IBoloRepository
    {
        //Injetando bolosJaquinContext com um metodo contrutor
        private readonly BolosJacquinContext _context; //ctlr + . para criar o metodo construtor automaticamente

        public BoloRepository(BolosJacquinContext context)
        {
            _context = context;
        }




        public async Task<bool> AtualizarAsync(int id, BoloRequestViewModel boloAtualizado) //antes era bolo, porem esse parametro estava conflitando com os de dentro do codido 
        {
            //localizar um bolo pelo id passado
            var bolo = await _context.Bolos
                .Include(b => b.Categoria)
                .Include(b => b.BoloImagens)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (bolo == null) //se bolo igual a nulo
                throw new KeyNotFoundException("Bolo não encontrado"); //lança uma excessao de bolo não encontrado 

            //aqui estamos pegando os valores antigos e os subtituinod pelos novos
            bolo.Nome = boloAtualizado.Nome ?? bolo.Nome; //se boloAtualizado.Nome for nulo, ele mantem o bolo.Nome atual, caso contrário, ele atualiza com o valor de boloAtualizado.Nome
            bolo.Descricao = boloAtualizado.Descricao;
            bolo.Preco = boloAtualizado.Preco;
            bolo.Peso = boloAtualizado.Peso;

            //para atualizar uma lista e categorias é necessario limpar a atual:
            bolo.Categoria.Clear();

            //aqui vamos pesquisar se elas existem no banco, caso existam, vamos adiciona-las
            var categorias = await ObterCategoriasAsync(boloAtualizado.Categorias);
            //foreach para percorrer a lista e adicionar a categoria verificada, ele identifica e adiciona nas novas que ele mapear do banco
            foreach (var categoria in categorias)
            {
                bolo.Categoria.Add(categoria);
            }

            //vamos fazer algo parecido para as imagens
            //Any: pergunta se tem algo dentro da lista, se tiver retorna true, se nao, false
            //RemoveRange: 
            if (bolo.BoloImagens.Any())
            {
                _context.BoloImagens.RemoveRange(bolo.BoloImagens);
                bolo.BoloImagens.Clear(); //se achou, remova pois vamos subtituit pelas novas

            }
            if (boloAtualizado.Imagens != null)
            {
                foreach (var imagem in boloAtualizado.Imagens)
                {
                    bolo.BoloImagens.Add(new BoloImagen //imagem com n pois o entity framework o gerou desta maneira
                    {
                        CaminhoImagem = imagem,
                    });
                }
            }

            await _context.SaveChangesAsync(); //salva as alterações no banco de dados, pois ao atualizar nos mudamos dados **get nao precisa salvar 
            return true;
        }





        public async Task<BoloResponseViewModel?> BuscarPorIdAsync(int id)
        {
            var bolo = await _context.Bolos
                .Include(b => b.Categoria)
                .Include(b => b.BoloImagens)
                .FirstOrDefaultAsync(b => b.Id == id); //aqui ele compara o id que é recebido no inicio do metodo(o ali em cima, dentro dos parenteses)

            return bolo == null ? null : MapToResponse(bolo); //ele permite nulos por causa do ? em "BoloResponseViewModel?"
        }






        public Task<BoloResponseViewModel> CadastrarAsync(BoloRequestViewModel bolo)
        {
            throw new NotImplementedException();
        }






        public async Task<IEnumerable<BoloResponseViewModel>> ListarTodosAsync()
        {
            //lembrando que IEnumerable é uma lista que apenas retorna os dados, sem possibilidade de adicionar u remover itens, somente leitura
            var bolos = await _context.Bolos
                .Include(b => b.Categoria)
                .Include(b => b.BoloImagens)
                .ToListAsync();

            //Select aplica tal coisa para cada um da lista
            //lembrando qeu o MapToResponde é uma tradução do item inteiro Bolo para o BoloResponseViewModel
            return bolos.Select(MapToResponse);
        }






        public Task<bool> RemoverAsync(int id)
        {
            throw new NotImplementedException();
        }





        //mapToResponse:

        private static BoloResponseViewModel MapToResponse(Bolo bolo)
        {
            return new BoloResponseViewModel
            {
                id = bolo.Id,
                Nome = bolo.Nome,
                Descricao = bolo.Descricao,
                Preco = bolo.Preco,
                Peso = bolo.Peso,
                Categorias = bolo.Categoria.Select(c => c.Nome).ToList(),
                Imagens = bolo.BoloImagens.Select(i => i.CaminhoImagem).ToList()

            };
        }


        //
        private async Task<List<Categoria>> ObterCategoriasAsync(IEnumerable<string>? categorias)
        {
            var lista = new List<Categoria>();


            if (categorias == null)
                return lista;


            foreach (var nome in categorias
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Select(n => n.Trim())
                .Distinct(StringComparer.OrdinalIgnoreCase))
            {
                var categoria = await _context.Categorias
                    .FirstOrDefaultAsync(c => c.Nome == nome);


                //condição
                if (categoria == null)
                {
                    categoria = new Categoria //criando objeto
                    {
                        Nome = nome,
                    };

                    _context.Categorias.Add(categoria);
                }

                //adicionar 
                lista.Add(categoria);
            }

            return lista;
        }




    }
}
