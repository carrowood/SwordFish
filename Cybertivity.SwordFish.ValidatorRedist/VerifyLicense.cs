using System;
using System.Security.Cryptography;
using System.IO;
using System.Text;

namespace Cybertivity.SwordFish.ValidationLib
{

	public sealed class VerifyLicense
	{
		private VerifyLicense()
		{

		}

		private static bool ValidateLicense(string publicXMLKey ,byte[] userInfo ,byte[] license)
		{
			if(publicXMLKey==null || userInfo==null || license==null){
				throw new ArgumentNullException();
			}
			if(publicXMLKey==String.Empty || userInfo.Length==0 || license.Length==0){
				throw new ArgumentException("Parameters must not be empty");
			}

			RSACryptoServiceProvider rsad = new RSACryptoServiceProvider();
			rsad.FromXmlString(publicXMLKey);
			return rsad.VerifyData(userInfo, new SHA1CryptoServiceProvider(), license);

		}

		public static bool Verify(){
			const string LICENSE_FILE = "license.lic";
			const string USER_INFO_FILE = "userinfo.txt";
			const string PUBLIC_XML_KEY = "????????????????????????????????????????????";

			StreamReader sr = File.OpenText(LICENSE_FILE);
			byte[] license = Convert.FromBase64String(sr.ReadLine());
			sr.Close();

			sr = File.OpenText(USER_INFO_FILE);
			byte[] userinfo = Encoding.Unicode.GetBytes(sr.ReadLine());
			sr.Close();

			return ValidateLicense(PUBLIC_XML_KEY,userinfo,license);
		}
	}
}
