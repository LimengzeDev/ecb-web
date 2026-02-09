using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace XueYun.Common.DEncrypt
{
	// Token: 0x02000021 RID: 33
	public class RSACryption
	{
		// Token: 0x060000AC RID: 172 RVA: 0x00006EB4 File Offset: 0x000050B4
		public void RSAKey(out string xmlKeys, out string xmlPublicKey)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			xmlKeys = rsacryptoServiceProvider.ToXmlString(true);
			xmlPublicKey = rsacryptoServiceProvider.ToXmlString(false);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00006EDC File Offset: 0x000050DC
		public string RSAEncrypt(string xmlPublicKey, string m_strEncryptString)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(xmlPublicKey);
			byte[] bytes = new UnicodeEncoding().GetBytes(m_strEncryptString);
			byte[] inArray = rsacryptoServiceProvider.Encrypt(bytes, false);
			return Convert.ToBase64String(inArray);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x00006F1C File Offset: 0x0000511C
		public string RSAEncrypt(string xmlPublicKey, byte[] EncryptString)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(xmlPublicKey);
			byte[] inArray = rsacryptoServiceProvider.Encrypt(EncryptString, false);
			return Convert.ToBase64String(inArray);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00006F50 File Offset: 0x00005150
		public string RSADecrypt(string xmlPrivateKey, string m_strDecryptString)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(xmlPrivateKey);
			byte[] rgb = Convert.FromBase64String(m_strDecryptString);
			byte[] bytes = rsacryptoServiceProvider.Decrypt(rgb, false);
			return new UnicodeEncoding().GetString(bytes);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00006F90 File Offset: 0x00005190
		public string RSADecrypt(string xmlPrivateKey, byte[] DecryptString)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(xmlPrivateKey);
			byte[] bytes = rsacryptoServiceProvider.Decrypt(DecryptString, false);
			return new UnicodeEncoding().GetString(bytes);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00006FC8 File Offset: 0x000051C8
		public bool GetHash(string m_strSource, ref byte[] HashData)
		{
			HashAlgorithm hashAlgorithm = HashAlgorithm.Create("MD5");
			byte[] bytes = Encoding.GetEncoding("GB2312").GetBytes(m_strSource);
			HashData = hashAlgorithm.ComputeHash(bytes);
			return true;
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00007000 File Offset: 0x00005200
		public bool GetHash(string m_strSource, ref string strHashData)
		{
			HashAlgorithm hashAlgorithm = HashAlgorithm.Create("MD5");
			byte[] bytes = Encoding.GetEncoding("GB2312").GetBytes(m_strSource);
			byte[] inArray = hashAlgorithm.ComputeHash(bytes);
			strHashData = Convert.ToBase64String(inArray);
			return true;
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00007040 File Offset: 0x00005240
		public bool GetHash(FileStream objFile, ref byte[] HashData)
		{
			HashAlgorithm hashAlgorithm = HashAlgorithm.Create("MD5");
			HashData = hashAlgorithm.ComputeHash(objFile);
			objFile.Close();
			return true;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00007070 File Offset: 0x00005270
		public bool GetHash(FileStream objFile, ref string strHashData)
		{
			HashAlgorithm hashAlgorithm = HashAlgorithm.Create("MD5");
			byte[] inArray = hashAlgorithm.ComputeHash(objFile);
			objFile.Close();
			strHashData = Convert.ToBase64String(inArray);
			return true;
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000070A8 File Offset: 0x000052A8
		public bool SignatureFormatter(string p_strKeyPrivate, byte[] HashbyteSignature, ref byte[] EncryptedSignatureData)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPrivate);
			RSAPKCS1SignatureFormatter rsapkcs1SignatureFormatter = new RSAPKCS1SignatureFormatter(rsacryptoServiceProvider);
			rsapkcs1SignatureFormatter.SetHashAlgorithm("MD5");
			EncryptedSignatureData = rsapkcs1SignatureFormatter.CreateSignature(HashbyteSignature);
			return true;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000070E8 File Offset: 0x000052E8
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

		// Token: 0x060000B7 RID: 183 RVA: 0x0000712C File Offset: 0x0000532C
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

		// Token: 0x060000B8 RID: 184 RVA: 0x00007170 File Offset: 0x00005370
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

		// Token: 0x060000B9 RID: 185 RVA: 0x000071C0 File Offset: 0x000053C0
		public bool SignatureDeformatter(string p_strKeyPublic, byte[] HashbyteDeformatter, byte[] DeformatterData)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPublic);
			RSAPKCS1SignatureDeformatter rsapkcs1SignatureDeformatter = new RSAPKCS1SignatureDeformatter(rsacryptoServiceProvider);
			rsapkcs1SignatureDeformatter.SetHashAlgorithm("MD5");
			return rsapkcs1SignatureDeformatter.VerifySignature(HashbyteDeformatter, DeformatterData);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x0000720C File Offset: 0x0000540C
		public bool SignatureDeformatter(string p_strKeyPublic, string p_strHashbyteDeformatter, byte[] DeformatterData)
		{
			byte[] rgbHash = Convert.FromBase64String(p_strHashbyteDeformatter);
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPublic);
			RSAPKCS1SignatureDeformatter rsapkcs1SignatureDeformatter = new RSAPKCS1SignatureDeformatter(rsacryptoServiceProvider);
			rsapkcs1SignatureDeformatter.SetHashAlgorithm("MD5");
			return rsapkcs1SignatureDeformatter.VerifySignature(rgbHash, DeformatterData);
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00007260 File Offset: 0x00005460
		public bool SignatureDeformatter(string p_strKeyPublic, byte[] HashbyteDeformatter, string p_strDeformatterData)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPublic);
			RSAPKCS1SignatureDeformatter rsapkcs1SignatureDeformatter = new RSAPKCS1SignatureDeformatter(rsacryptoServiceProvider);
			rsapkcs1SignatureDeformatter.SetHashAlgorithm("MD5");
			byte[] rgbSignature = Convert.FromBase64String(p_strDeformatterData);
			return rsapkcs1SignatureDeformatter.VerifySignature(HashbyteDeformatter, rgbSignature);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x000072B4 File Offset: 0x000054B4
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
