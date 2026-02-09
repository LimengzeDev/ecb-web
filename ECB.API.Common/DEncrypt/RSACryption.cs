using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace ECB.API.Common.DEncrypt
{
	// Token: 0x0200002A RID: 42
	public class RSACryption
	{
		// Token: 0x060001BD RID: 445 RVA: 0x0000E404 File Offset: 0x0000C604
		public void RSAKey(out string xmlKeys, out string xmlPublicKey)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			xmlKeys = rsacryptoServiceProvider.ToXmlString(true);
			xmlPublicKey = rsacryptoServiceProvider.ToXmlString(false);
		}

		// Token: 0x060001BE RID: 446 RVA: 0x0000E42C File Offset: 0x0000C62C
		public string RSAEncrypt(string xmlPublicKey, string m_strEncryptString)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(xmlPublicKey);
			byte[] bytes = new UnicodeEncoding().GetBytes(m_strEncryptString);
			byte[] inArray = rsacryptoServiceProvider.Encrypt(bytes, false);
			return Convert.ToBase64String(inArray);
		}

		// Token: 0x060001BF RID: 447 RVA: 0x0000E46C File Offset: 0x0000C66C
		public string RSAEncrypt(string xmlPublicKey, byte[] EncryptString)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(xmlPublicKey);
			byte[] inArray = rsacryptoServiceProvider.Encrypt(EncryptString, false);
			return Convert.ToBase64String(inArray);
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x0000E4A0 File Offset: 0x0000C6A0
		public string RSADecrypt(string xmlPrivateKey, string m_strDecryptString)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(xmlPrivateKey);
			byte[] rgb = Convert.FromBase64String(m_strDecryptString);
			byte[] bytes = rsacryptoServiceProvider.Decrypt(rgb, false);
			return new UnicodeEncoding().GetString(bytes);
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x0000E4E0 File Offset: 0x0000C6E0
		public string RSADecrypt(string xmlPrivateKey, byte[] DecryptString)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(xmlPrivateKey);
			byte[] bytes = rsacryptoServiceProvider.Decrypt(DecryptString, false);
			return new UnicodeEncoding().GetString(bytes);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000E518 File Offset: 0x0000C718
		public bool GetHash(string m_strSource, ref byte[] HashData)
		{
			HashAlgorithm hashAlgorithm = HashAlgorithm.Create("MD5");
			byte[] bytes = Encoding.GetEncoding("GB2312").GetBytes(m_strSource);
			HashData = hashAlgorithm.ComputeHash(bytes);
			return true;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000E550 File Offset: 0x0000C750
		public bool GetHash(string m_strSource, ref string strHashData)
		{
			HashAlgorithm hashAlgorithm = HashAlgorithm.Create("MD5");
			byte[] bytes = Encoding.GetEncoding("GB2312").GetBytes(m_strSource);
			byte[] inArray = hashAlgorithm.ComputeHash(bytes);
			strHashData = Convert.ToBase64String(inArray);
			return true;
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x0000E590 File Offset: 0x0000C790
		public bool GetHash(FileStream objFile, ref byte[] HashData)
		{
			HashAlgorithm hashAlgorithm = HashAlgorithm.Create("MD5");
			HashData = hashAlgorithm.ComputeHash(objFile);
			objFile.Close();
			return true;
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0000E5C0 File Offset: 0x0000C7C0
		public bool GetHash(FileStream objFile, ref string strHashData)
		{
			HashAlgorithm hashAlgorithm = HashAlgorithm.Create("MD5");
			byte[] inArray = hashAlgorithm.ComputeHash(objFile);
			objFile.Close();
			strHashData = Convert.ToBase64String(inArray);
			return true;
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000E5F8 File Offset: 0x0000C7F8
		public bool SignatureFormatter(string p_strKeyPrivate, byte[] HashbyteSignature, ref byte[] EncryptedSignatureData)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPrivate);
			RSAPKCS1SignatureFormatter rsapkcs1SignatureFormatter = new RSAPKCS1SignatureFormatter(rsacryptoServiceProvider);
			rsapkcs1SignatureFormatter.SetHashAlgorithm("MD5");
			EncryptedSignatureData = rsapkcs1SignatureFormatter.CreateSignature(HashbyteSignature);
			return true;
		}

		// Token: 0x060001C7 RID: 455 RVA: 0x0000E638 File Offset: 0x0000C838
		public bool SignatureFormatter(string p_strKeyPrivate, byte[] HashbyteSignature, ref string m_strEncryptedSignatureData)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPrivate);
			RSAPKCS1SignatureFormatter rsapkcs1SignatureFormatter = new RSAPKCS1SignatureFormatter(rsacryptoServiceProvider);
			rsapkcs1SignatureFormatter.SetHashAlgorithm("MD5");
			byte[] inArray = rsapkcs1SignatureFormatter.CreateSignature(HashbyteSignature);
			m_strEncryptedSignatureData = Convert.ToBase64String(inArray);
			return true;
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000E67C File Offset: 0x0000C87C
		public bool SignatureFormatter(string p_strKeyPrivate, string m_strHashbyteSignature, ref byte[] EncryptedSignatureData)
		{
			byte[] rgbHash = Convert.FromBase64String(m_strHashbyteSignature);
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPrivate);
			RSAPKCS1SignatureFormatter rsapkcs1SignatureFormatter = new RSAPKCS1SignatureFormatter(rsacryptoServiceProvider);
			rsapkcs1SignatureFormatter.SetHashAlgorithm("MD5");
			EncryptedSignatureData = rsapkcs1SignatureFormatter.CreateSignature(rgbHash);
			return true;
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000E6C0 File Offset: 0x0000C8C0
		public bool SignatureFormatter(string p_strKeyPrivate, string m_strHashbyteSignature, ref string m_strEncryptedSignatureData)
		{
			byte[] rgbHash = Convert.FromBase64String(m_strHashbyteSignature);
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPrivate);
			RSAPKCS1SignatureFormatter rsapkcs1SignatureFormatter = new RSAPKCS1SignatureFormatter(rsacryptoServiceProvider);
			rsapkcs1SignatureFormatter.SetHashAlgorithm("MD5");
			byte[] inArray = rsapkcs1SignatureFormatter.CreateSignature(rgbHash);
			m_strEncryptedSignatureData = Convert.ToBase64String(inArray);
			return true;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x0000E710 File Offset: 0x0000C910
		public bool SignatureDeformatter(string p_strKeyPublic, byte[] HashbyteDeformatter, byte[] DeformatterData)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPublic);
			RSAPKCS1SignatureDeformatter rsapkcs1SignatureDeformatter = new RSAPKCS1SignatureDeformatter(rsacryptoServiceProvider);
			rsapkcs1SignatureDeformatter.SetHashAlgorithm("MD5");
			return rsapkcs1SignatureDeformatter.VerifySignature(HashbyteDeformatter, DeformatterData);
		}

		// Token: 0x060001CB RID: 459 RVA: 0x0000E758 File Offset: 0x0000C958
		public bool SignatureDeformatter(string p_strKeyPublic, string p_strHashbyteDeformatter, byte[] DeformatterData)
		{
			byte[] rgbHash = Convert.FromBase64String(p_strHashbyteDeformatter);
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPublic);
			RSAPKCS1SignatureDeformatter rsapkcs1SignatureDeformatter = new RSAPKCS1SignatureDeformatter(rsacryptoServiceProvider);
			rsapkcs1SignatureDeformatter.SetHashAlgorithm("MD5");
			return rsapkcs1SignatureDeformatter.VerifySignature(rgbHash, DeformatterData);
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000E7A8 File Offset: 0x0000C9A8
		public bool SignatureDeformatter(string p_strKeyPublic, byte[] HashbyteDeformatter, string p_strDeformatterData)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPublic);
			RSAPKCS1SignatureDeformatter rsapkcs1SignatureDeformatter = new RSAPKCS1SignatureDeformatter(rsacryptoServiceProvider);
			rsapkcs1SignatureDeformatter.SetHashAlgorithm("MD5");
			byte[] rgbSignature = Convert.FromBase64String(p_strDeformatterData);
			return rsapkcs1SignatureDeformatter.VerifySignature(HashbyteDeformatter, rgbSignature);
		}

		// Token: 0x060001CD RID: 461 RVA: 0x0000E7F8 File Offset: 0x0000C9F8
		public bool SignatureDeformatter(string p_strKeyPublic, string p_strHashbyteDeformatter, string p_strDeformatterData)
		{
			byte[] rgbHash = Convert.FromBase64String(p_strHashbyteDeformatter);
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPublic);
			RSAPKCS1SignatureDeformatter rsapkcs1SignatureDeformatter = new RSAPKCS1SignatureDeformatter(rsacryptoServiceProvider);
			rsapkcs1SignatureDeformatter.SetHashAlgorithm("MD5");
			byte[] rgbSignature = Convert.FromBase64String(p_strDeformatterData);
			return rsapkcs1SignatureDeformatter.VerifySignature(rgbHash, rgbSignature);
		}
	}
}
