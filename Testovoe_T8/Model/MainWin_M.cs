using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Testovoe_T8_Zadanie_1.Model.Classes;


namespace Testovoe_T8_Zadanie_1.Model
{
	public class MainWin_M
	{
		public static (double p_output, double noise, double osnr) Calculation(double p_input, ObservableCollection<XParameters> XParametersList)
		{
			double p_output = 0;
			double noise = 0;
			double osnr = 0;

			p_output = Log_To_Lin(p_input);

			foreach (XParameters xParameters in XParametersList)
			{
				//мощность снижается на a_i
				p_output -= Log_To_Lin(xParameters.A);
				if (p_output < 0) p_output = 0;
				// шум уменьшается на a_i
				noise -= Log_To_Lin(xParameters.A);
				if(noise < 0) noise = 0;
				// Мощность увеличивается на g_i (усиление)
				p_output += Log_To_Lin(xParameters.G);
				// Шум увеличивается на g_i (усиление)
				noise += Log_To_Lin(xParameters.N);
			}

			p_output = Lin_To_Log(p_output);
			noise = Lin_To_Log(noise);
			osnr = p_output - noise;

			return (Math.Round(p_output, 5), Math.Round(noise, 5), Math.Round(osnr, 5) );
		}

		private static double Log_To_Lin(double x)
		{
			if(x >= 0 && double.IsFinite(x))
			{
				return Math.Pow(10, x / 10);
			}
            else
            {
				return x;
            }
            
		}

		private static double Lin_To_Log(double x)
		{
			if (x >= 0 && double.IsFinite(x))
			{
				return 10 * Math.Log10(x);
			}
			else
			{
				return x;
			}
		}

	}
}
