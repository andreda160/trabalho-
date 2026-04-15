using System;
using System.Text;
using System.Windows;
using umfg.venda.app.Abstracts;
using umfg.venda.app.ViewModels;

namespace umfg.venda.app.Commands
{
    internal sealed class ReceberPagamentoCommand : AbstractCommand
    {
        public override bool CanExecute(object? parameter)
        {
            var vm = parameter as ReceberPedidoViewModel;
            if (vm is null) return false;

            return !string.IsNullOrWhiteSpace(vm.NomeCartao)
                && vm.NumeroCartao > 0
                && vm.CVV > 0
                && vm.MesSelecionado > 0
                && vm.AnoSelecionado > 0
                && vm.TipoCartao > 0;
        }

        public override void Execute(object? parameter)
        {
            var vm = parameter as ReceberPedidoViewModel;
            if (vm is null)
            {
                MessageBox.Show("Parâmetro obrigatório não informado! Verifique.");
                return;
            }

            var erros = new StringBuilder();

            if (string.IsNullOrWhiteSpace(vm.NomeCartao))
                erros.AppendLine("• Nome no cartão é obrigatório.");

            if (vm.TipoCartao <= 0)
                erros.AppendLine("• Selecione um tipo de cartão.");

            if (vm.NumeroCartao <= 0)
                erros.AppendLine("• Número do cartão é obrigatório.");
            else if (!ValidarLuhn(vm.NumeroCartao.ToString()))
                erros.AppendLine("• Número do cartão é inválido.");

            if (vm.CVV <= 0)
                erros.AppendLine("• CVV é obrigatório.");
            else if (vm.CVV.ToString().Length != 3)
                erros.AppendLine("• CVV deve conter exatamente 3 dígitos.");

            if (vm.MesSelecionado <= 0 || vm.AnoSelecionado <= 0)
            {
                erros.AppendLine("• Data de validade é obrigatória.");
            }
            else
            {
                // Último dia do mês selecionado
                var validade = new DateTime(vm.AnoSelecionado, vm.MesSelecionado, 1).AddMonths(1).AddDays(-1);
                if (validade < DateTime.Today)
                    erros.AppendLine("• Data de validade do cartão está expirada.");
            }

            if (erros.Length > 0)
            {
                MessageBox.Show(erros.ToString(), "Campos inválidos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (erros.Length > 0)
            {
                MessageBox.Show(erros.ToString(), "Campos inválidos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var resultado = MessageBox.Show("Pagamento recebido com sucesso!", "Sucesso", MessageBoxButton.OK, MessageBoxImage.Information);
            if (resultado == MessageBoxResult.OK)
                vm.VoltarParaMain();
        }

        private static bool ValidarLuhn(string numero)
        {
            int soma = 0;
            bool dobrar = false;

            for (int i = numero.Length - 1; i >= 0; i--)
            {
                if (!char.IsDigit(numero[i])) return false;

                int digito = numero[i] - '0';

                if (dobrar)
                {
                    digito *= 2;
                    if (digito > 9) digito -= 9;
                }

                soma += digito;
                dobrar = !dobrar;
            }

            return soma % 10 == 0;
        }
    }
}