using System;
using System.Security.Cryptography;
using System.IO;
using System.Text;

namespace Cybertivity.SwordFish.GenerationLib {
	/// <summary>
	/// 
	/// </summary>
	public class LicenseManager {
		public string _privateKeyFile;
		public string _licenseFile;

		public LicenseManager() {
			new LicenseManager("privatepublickey.xml","license.lic");
		}

		public LicenseManager(string privateKeyFile, string licenseFile) {
			if(privateKeyFile==null || licenseFile==null){
				throw new ArgumentNullException();
			}else if(privateKeyFile==String.Empty || licenseFile==String.Empty ){
				throw new ArgumentException("Parameters must not be empty");
			}else if(! File.Exists(privateKeyFile)){
				throw new Exception("privateKeyFile does not exist");
			}else{
				_privateKeyFile = privateKeyFile;
				_licenseFile = licenseFile;

			}
		}

		public string Create(string encryptText){
			if(encryptText==null || encryptText==String.Empty){
				throw new ArgumentException();
			}

			RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
			StreamReader sr = File.OpenText(_privateKeyFile);
			rsa.FromXmlString(sr.ReadLine());
			sr.Close();

			byte[] licenseBytes = Encoding.Unicode.GetBytes(encryptText);
			byte[] encryptBytes = rsa.SignData(licenseBytes,new SHA1CryptoServiceProvider());
			string signedLicense = Convert.ToBase64String(encryptBytes);

			StreamWriter sw = File.CreateText(_licenseFile);
			sw.WriteLine(signedLicense);
			sw.Close();

			return signedLicense;
		}

	}//end class

	public sealed class KeyGenerator{
		private string _privateKeyFile;
		private string _publicKeyFile;

		public KeyGenerator(){
			new KeyGenerator("publicprivatekey.xml","publickey.xml");
		}
			
		public KeyGenerator(string privateKeyFile , string publicKeyFile){
			if(privateKeyFile==null || publicKeyFile==null){
				throw new ArgumentNullException();
			}else if(privateKeyFile==String.Empty || publicKeyFile==String.Empty ){
				throw new ArgumentException("Parameters must not be empty");
			}else{
				_privateKeyFile = privateKeyFile;
				_publicKeyFile = publicKeyFile;
			}
		}

		public void Generate(){
			string privatePublicKey;
			string publicKey;			
			RSACryptoServiceProvider rsa = new RSACryptoServiceProvider();
		
			privatePublicKey = rsa.ToXmlString(true);
			publicKey = rsa.ToXmlString(false);
			
			StreamWriter sw = File.CreateText(_privateKeyFile);
			sw.WriteLine(privatePublicKey);
			sw.Close();

			sw = File.CreateText(_publicKeyFile);
			sw.WriteLine(publicKey);
			sw.Close();
		}

	}//end class
}//end namespace
