using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Testovoe_T8_Zadanie_1.Model;
using Testovoe_T8_Zadanie_1.Model.Classes;


namespace Testovoe_T8_Zadanie_1.ViewModel
{
	[ObservableObject]
    public partial class MainWin_VM
	{

		public MainWin_VM()
		{
			XParametersList = new ObservableCollection<XParameters>()
			{
				new XParameters() { A = 1, G = 4, N = 2},
				new XParameters() { A = 3, G = 4, N = 5},
				new XParameters() { A = 4, G = 2, N = 1},
			};

            foreach (var param in XParametersList)
                param.ParametersChanged += Calculate;

            XParametersList.CollectionChanged += (s, e) =>
            {
                if (e.NewItems != null)
                {
                    foreach (XParameters newItem in e.NewItems)
                    {
                        newItem.ParametersChanged += Calculate;
                    }
                }
            };


            P_input = 10;
		}

		#region input

		[ObservableProperty]
		private ObservableCollection<XParameters> xParametersList = new();
		partial void OnXParametersListChanged(ObservableCollection<XParameters> value) => Calculate();

        [ObservableProperty]
		private XParameters? xParameters_Selected;

		[ObservableProperty]
		private double _p_input;
        partial void OnP_inputChanged(double value) => Calculate();

        #endregion

        #region output

		[ObservableProperty]
        private double _p_output;

		[ObservableProperty]
		private double noise;

		[ObservableProperty]
		private double _osnr;

		#endregion

		[RelayCommand]
		private void AddParameters()
		{
			XParametersList.Add(new XParameters());
			Calculate();
		}

		[RelayCommand]
		private void RemoveParameters()
		{
			if(XParameters_Selected is not null)
			{
				XParametersList.Remove(XParameters_Selected);
				Calculate();
			}
			else
			{
				MessageBox.Show("Параметры для удаления не выбраны!","Внимание!");
			}
		}

		private void Calculate()
		{
            (P_output, Noise, Osnr) = MainWin_M.Calculation(P_input, XParametersList);
		}

	}
}
