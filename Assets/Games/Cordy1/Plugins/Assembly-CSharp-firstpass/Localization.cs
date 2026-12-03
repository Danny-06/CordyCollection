public class Localization
{
	public enum Locale
	{
		Undefined = -1,
		UnitedStates = 0,
		Switzerland = 1,
		NewZealand = 2,
		Finland = 3,
		UnitedKingdom = 4,
		Germany = 5,
		Japan = 6,
		Italy = 7,
		France = 8,
		Norway = 9,
		Singapore = 10,
		Denmark = 11,
		Netherlands = 12,
		Austria = 13,
		Spain = 14,
		HongKong = 15,
		Canada = 16,
		Ireland = 17,
		Sweden = 18,
		Belgium = 19,
		Australia = 20,
		Portugal = 21
	}

	public enum Language
	{
		English = 0
	}

	public enum Currency
	{
		USD = 0,
		NZD = 1,
		CHF = 2,
		EUR = 3,
		GBP = 4,
		JPY = 5,
		NOK = 6,
		SGD = 7,
		DKK = 8,
		HKD = 9,
		CAD = 10,
		SEK = 11,
		AUD = 12
	}

	public static Locale CurrentLocale = Locale.Undefined;

	public Currency CurrentCurrency
	{
		get
		{
			switch (CurrentLocale)
			{
			case Locale.Undefined:
				return Currency.USD;
			case Locale.UnitedStates:
				return Currency.USD;
			case Locale.Switzerland:
				return Currency.CHF;
			case Locale.NewZealand:
				return Currency.NZD;
			case Locale.Finland:
				return Currency.EUR;
			case Locale.UnitedKingdom:
				return Currency.GBP;
			case Locale.Germany:
				return Currency.EUR;
			case Locale.Japan:
				return Currency.JPY;
			case Locale.Italy:
				return Currency.EUR;
			case Locale.France:
				return Currency.EUR;
			case Locale.Norway:
				return Currency.NOK;
			case Locale.Singapore:
				return Currency.SGD;
			case Locale.Denmark:
				return Currency.DKK;
			case Locale.Netherlands:
				return Currency.EUR;
			case Locale.Austria:
				return Currency.EUR;
			case Locale.Spain:
				return Currency.EUR;
			case Locale.HongKong:
				return Currency.HKD;
			case Locale.Canada:
				return Currency.CAD;
			case Locale.Ireland:
				return Currency.EUR;
			case Locale.Sweden:
				return Currency.SEK;
			case Locale.Belgium:
				return Currency.EUR;
			case Locale.Australia:
				return Currency.AUD;
			case Locale.Portugal:
				return Currency.EUR;
			default:
				return Currency.USD;
			}
		}
	}

	public static Language CurrentLanguage
	{
		get
		{
			return Language.English;
		}
	}
}
