using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Jaratkezelo
{
	internal class JaratkezeloTests
	{
		private Jaratkezelo kezelo;

		[SetUp]
		public void Setup()
		{
			kezelo= new Jaratkezelo();
		}

		[Test]
		public void UjJarat_Helyesadatokkal_SikeresLetrehozas()
		{
			kezelo.ujJarat("GC123", "BP", "LB", new DateTime(2025, 1, 2, 10, 20, 0, 0));

			Assert.Pass();
		}

		[Test]
		public void UjJarat_Dupla_ArgumentExeptions()
		{
			kezelo.ujJarat("GC123", "BP", "LB", new DateTime(2025, 1, 3, 2, 15, 0, 0));

			Assert.Throws<ArgumentException>(() =>
			{
				kezelo.ujJarat("GC123", "BP", "LB", new DateTime(2025, 1, 8, 2, 15, 0, 0));
			});
		}

		[Test]
		public void Keses_Hozzaad_PozitivKeses()
		{
			kezelo.ujJarat("GC123", "BP", "LB", new DateTime(2025, 9, 3, 2, 15, 0, 0));
			kezelo.Kesesek("GC123", 20);

			var indulas = kezelo.MikorfogIndulni("GC123");

			Assert.Equals(20, (indulas-kezelo.MikorfogIndulni("GC123").AddMinutes(-10)).Minutes);
		}

		[Test]
		public void Keses_Negativkeses_Denemnullaosszeg()
		{
			kezelo.ujJarat("GC123", "BP", "LB", new DateTime(2025, 11, 3, 2, 15, 0, 0));
		}
	}
}
