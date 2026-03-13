namespace Obdelnik.Models
{
	public class Obdelnik1
	{
		public int StranaA { get; set; }
		public int StranaB { get; set; }
		public int Obvod { get; set; }
		public int Obsah { get; set; }
		public double Uhlopricka { get; set; }

		private void VypocetObsahu()
		{
			Obsah = StranaA * StranaB;
		}

		private void VypocetObvodu()
		{
			Obvod = 2 * (StranaA + StranaB);
		}

		private void VypocetUhlopricky()
		{
			Uhlopricka = Math.Sqrt(StranaA*StranaA + Math.Pow(StranaB, 2));
		}
		public void Vypocet()
		{
			VypocetObsahu();
			VypocetObvodu();
			VypocetUhlopricky();
		}
	}
}
