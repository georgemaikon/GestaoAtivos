using FluentValidation;

namespace GestaoAtivos.Aplicacao.TiposAtivo.Cadastrar;

public class CadastrarTipoAtivoValidador : AbstractValidator<CadastrarTipoAtivoComando>
{
    public CadastrarTipoAtivoValidador()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome é obrigatório.")
            .MaximumLength(100).WithMessage("O nome não pode ultrapassar 100 caracteres.");

        RuleFor(x => x.Descricao)
            .NotEmpty().WithMessage("A descrição é obrigatória.")
            .MaximumLength(500).WithMessage("A descrição não pode ultrapassar 500 caracteres.");
    }
}
