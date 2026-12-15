using System.IO;

public class CreaturePassiveDataManager : DataManager<CreaturePassiveData>
{
	private static CreaturePassiveDataManager _instance;

	public static CreaturePassiveDataManager Instance
	{
		get
		{
			if (_instance == null)
			{
				string path = Path.Combine("db_CreaturePassives");
				_instance = new CreaturePassiveDataManager(path);
			}
			return _instance;
		}
	}

	public CreaturePassiveDataManager(string path)
	{
		base.FilePath = path;
	}
}
