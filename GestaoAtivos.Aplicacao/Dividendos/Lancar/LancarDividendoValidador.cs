using FluentValidation;

namespace GestaoAtivos.Aplicacao.Dividendos.Lancar;

public class LancarDividendoValidador : AbstractValidator<LancarDividendoComando>
{
    public LancarDividendoValidador()
    {
        RuleFor(x => x.AtivoId)
            .NotEmpty().WithMessage("O ativo é obrigatório.");

        RuleFor(x => x.DataEx)
            .NotEmpty().WithMessage("A data ex-dividendo é obrigatória.");

        RuleFor(x => x.DataPagamento)
            .NotEmpty().WithMessage("A data de pagamento é obrigatória.")
            .GreaterThanOrEqualTo(x => x.DataEx).WithMessage("A data de pagamento não pode ser anterior à data ex-dividendo.");

        RuleFor(x => x.ValorPorCota)
            .GreaterThan(0).WithMessage("O valor por cota deve ser maior que zero.");

        RuleFor(x => x.QuantidadeNaData)
            .GreaterThan(0).WithMessage("A quantidade na data deve ser maior que zero.")
            .When(x => x.QuantidadeNaData.HasValue);
    }
}
