using FluentValidation;

namespace GestaoAtivos.Aplicacao.Operacoes.RegistrarVenda;

public class RegistrarVendaValidador : AbstractValidator<RegistrarVendaComando>
{
    public RegistrarVendaValidador()
    {
        RuleFor(x => x.AtivoId)
            .NotEmpty().WithMessage("O ativo é obrigatório.");

        RuleFor(x => x.Data)
            .NotEmpty().WithMessage("A data da venda é obrigatória.");

        RuleFor(x => x.Quantidade)
            .GreaterThan(0).WithMessage("A quantidade deve ser maior que zero.");

        RuleFor(x => x.PrecoUnitario)
            .GreaterThan(0).WithMessage("O preço de venda deve ser maior que zero.");
    }
}
