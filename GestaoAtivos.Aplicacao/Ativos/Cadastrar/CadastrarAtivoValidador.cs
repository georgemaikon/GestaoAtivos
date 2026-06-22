using FluentValidation;

namespace GestaoAtivos.Aplicacao.Ativos.Cadastrar;

public class CadastrarAtivoValidador : AbstractValidator<CadastrarAtivoComando>
{
    public CadastrarAtivoValidador()
    {
        RuleFor(x => x.Ticker)
            .NotEmpty().WithMessage("O ticker é obrigatório.")
            .MaximumLength(10).WithMessage("O ticker não pode ultrapassar 10 caracteres.");

        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome é obrigatório.")
            .MaximumLength(200).WithMessage("O nome não pode ultrapassar 200 caracteres.");

        RuleFor(x => x.TipoAtivoId)
            .NotEmpty().WithMessage("O tipo de ativo é obrigatório.");
    }
}
