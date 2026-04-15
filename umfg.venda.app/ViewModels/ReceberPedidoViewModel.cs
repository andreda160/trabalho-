using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using umfg.venda.app.Abstracts;
using umfg.venda.app.Commands;
using umfg.venda.app.Interfaces;
using umfg.venda.app.Models;

namespace umfg.venda.app.ViewModels
{
    internal sealed class ReceberPedidoViewModel : AbstractViewModel
    {
        private PedidoModel _pedido = new();
        private long _numeroCartao = 0;
        private long _cvv = 0;
        private string _nomeCartao = string.Empty;
        private int _mesSelecionado;
        private int _anoSelecionado;

        public List<int> Meses { get; } = Enumerable.Range(1, 12).ToList();
        public List<int> Anos { get; } = Enumerable.Range(DateTime.Now.Year, 11).ToList();

        public ReceberPagamentoCommand Receber { get; private set; } = new();

        public long NumeroCartao
        {
            get => _numeroCartao;
            set { SetField(ref _numeroCartao, value); Receber.RaiseCanExecuteChanged(); }
        }

        public long CVV
        {
            get => _cvv;
            set { SetField(ref _cvv, value); Receber.RaiseCanExecuteChanged(); }
        }

        public string NomeCartao
        {
            get => _nomeCartao;
            set { SetField(ref _nomeCartao, value); Receber.RaiseCanExecuteChanged(); }
        }

        public int MesSelecionado
        {
            get => _mesSelecionado;
            set { SetField(ref _mesSelecionado, value); Receber.RaiseCanExecuteChanged(); }
        }

        public int AnoSelecionado
        {
            get => _anoSelecionado;
            set { SetField(ref _anoSelecionado, value); Receber.RaiseCanExecuteChanged(); }
        }

        public DateTime DataValidade => _mesSelecionado > 0 && _anoSelecionado > 0
            ? new DateTime(_anoSelecionado, _mesSelecionado, 1)
            : DateTime.MinValue;

        public PedidoModel Pedido
        {
            get => _pedido;
            set => SetField(ref _pedido, value);
        }

        public ReceberPedidoViewModel(UserControl userControl, IObserver observer, PedidoModel pedido)
            : base("Receber Pedido")
        {
            UserControl = userControl ?? throw new ArgumentNullException(nameof(userControl));
            MainWindow = observer ?? throw new ArgumentNullException(nameof(observer));
            Pedido = pedido ?? throw new ArgumentNullException(nameof(pedido));
            Add(observer);
        }

        private int _tipoCartao = 0;

        public int TipoCartao
        {
            get => _tipoCartao;
            set { SetField(ref _tipoCartao, value); Receber.RaiseCanExecuteChanged(); }
        }
        public void VoltarParaMain()
        {
            UserControl = null;
            Notify();
        }

    }
}