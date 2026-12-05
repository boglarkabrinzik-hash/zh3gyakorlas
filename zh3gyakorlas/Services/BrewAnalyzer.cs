namespace zh3gyakorlas.Services
{
   
    
        public class BrewAnalyzer
        {
            // EY% = (víz - 2 * dózis) * TDS% / dózis
            public static double ExtractionYield(double dozis, double viz, double tds)
            {
                double ital = viz - 2 * dozis;
                return ital * tds / dozis;
            }

            // F = 100 * e^( -(napok - 14)^2 / 200 )
            public static double Freshness(int napok)
            {
                double elteres = napok - 14;
                return 100 * Math.Exp(-(elteres * elteres) / 200);
            }

            public static string Verdict(double kioldasiArany)
            {
                if (kioldasiArany == 0)
                {
                    return "Nincs TDS mérés.";
                }
                if (kioldasiArany < 18)
                {
                    return "Alulextrahált – őrölj finomabbra.";
                }
                if (kioldasiArany > 22)
                {
                    return "Túlextrahált – őrölj durvábbra.";
                }
                return "Jól extrahált – így tovább!";
            }
        }

        public class Elemzes
        {
            public double KioldasiArany { get; set; }
            public double Frissesseg { get; set; }
            public int Napok { get; set; }
            public string Ertekeles { get; set; } = "";
        }
    }
