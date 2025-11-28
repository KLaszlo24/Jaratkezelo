namespace Jaratkezelo
{
    public class Jaratkezelo
    {
        private Dictionary<string, Jarat> jarat = new Dictionary<string, Jarat>();
        public void ujJarat(string jaratSzam, string repterHonnan, string repterHova, DateTime indulas)
        {
            if (string.IsNullOrWhiteSpace(repterHonnan) || string.IsNullOrWhiteSpace(repterHova))
            {
                throw new ArgumentException("Nem lehet üres adat");
            }

            if (jarat.ContainsKey(jaratSzam))
            {
                throw new ArgumentException("Ilyen jarat nem letezik");
            }

            jarat.Add(jaratSzam, new Jarat(jaratSzam, repterHonnan, repterHova, indulas));



        }

		public void Kesesek(string jaratSzam, int keses)
		{
            if (!jarat.ContainsKey(jaratSzam))
            {
                throw new ArgumentException("nem létezik járatszám");
            }
            var jaratok=jarat[jaratSzam];
            int kesesUj = jaratok.Keses + keses;

            if (kesesUj < 0)
            {
                throw new ArgumentException("Nem lehet negatív a késések összesen");
            }

            jaratok.Keses = kesesUj;
		}

        public DateTime MikorfogIndulni(string jaratSzam)
        {
            if (!jarat.ContainsKey(jaratSzam))
            {
                throw new ArgumentException("Nincs ilyen járat");
            }

            var jaratok= jarat[jaratSzam]; 
            return jaratok.Indulas.AddMinutes(jaratok.Keses);
        }

        public List<string> JaratokaRepuloterrol(string repter)
        {
            List<string> list = new List<string>();

            foreach(var jaratok in jarat.Values)
            {
                if (jaratok.RepterHonnan == repter)
                {
                    list.Add(jaratok.JaratSzam);
                }
            }
            return list;
        }

	}

        public class Jarat
        {
			public Jarat(string jaratSzam, string repterHonnan, string repterHova, DateTime indulas)
			{
				JaratSzam = jaratSzam;
				RepterHonnan = repterHonnan;
				RepterHova = repterHova;
				Indulas = indulas;
			}

			public string JaratSzam{ get; }
			public string RepterHonnan { get; }
			public string RepterHova { get; }
			public DateTime Indulas { get;}
            public int Keses { get;  set; } = 0;

		}
    }

