using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Testovoe_T8_Zadanie_1.Model.Classes
{
	[ObservableObject]
	public partial class XParameters
	{
		public Action? ParametersChanged;

		[ObservableProperty]
		private double _a;
		partial void OnAChanged(double value) => ParametersChanged?.Invoke();

		[ObservableProperty]
        private double _g;
		partial void OnGChanged(double value) => ParametersChanged?.Invoke();

		[ObservableProperty]
		private double _n;
		partial void OnNChanged(double value) => ParametersChanged?.Invoke();


	}
}
