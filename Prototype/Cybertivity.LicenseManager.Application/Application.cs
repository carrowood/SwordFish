using System;
using System.Security.Cryptography;
using System.Data;
using System.Data.SqlClient;

namespace Cybertivity.LicenseManager
{

	public class Application
	{
		private string _publicPrivateKey;
		private string _privateKey;
		private int _maxFunctionalityLevel = 1;
		private bool _createMultiUserLicenses = false;
		private long _id = 0;

		/// <summary>
		/// Used to create a new Application object and generate new keys
		/// </summary>
		/// <param name="maxFunctionalityLevel"></param>
		/// <param name="createMultiUserLicenses"></param>
		public Application(int maxFunctionalityLevel, bool createMultiUserLicenses)
		{
			_maxFunctionalityLevel = maxFunctionalityLevel;
			_createMultiUserLicenses = createMultiUserLicenses;
			GenerateKeys();
		}

		/// <summary>
		/// Used to create a Application object that represents one already in the database
		/// </summary>
		/// <param name="maxFunctionalityLevel"></param>
		/// <param name="createMultiUserLicenses"></param>
		public Application(long _id, string connString) {
			//get from db
//			SqlCommand cmd = new SqlCommand();
//			cmd.Connection = connString;
//			cmd.CommandType = CommandType.Text;
//			cmd.CommandText =
//				"SELECT DISTINCT name " +
//				"FROM master..sysdatabases " +
//				"ORDER BY name ";
//			nameField = "name";
//
//			rdr = cmd.ExecuteReader();
		}

		private void Generate(){
			RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
		
			_publicPrivateKey = rsa.ToXmlString(true);
			_privateKey = rsa.ToXmlString(false);
		}
	}
}
