using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace OA.Common.DEncrypt
{
	// Token: 0x02000020 RID: 32
	public class RSACryption
	{
		// Token: 0x06000097 RID: 151 RVA: 0x00004B48 File Offset: 0x00002D48
		public void RSAKey(out string xmlKeys, out string xmlPublicKey)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			xmlKeys = rsacryptoServiceProvider.ToXmlString(true);
			xmlPublicKey = rsacryptoServiceProvider.ToXmlString(false);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004B70 File Offset: 0x00002D70
		public string RSAEncrypt(string xmlPublicKey, string m_strEncryptString)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(xmlPublicKey);
			byte[] bytes = new UnicodeEncoding().GetBytes(m_strEncryptString);
			byte[] inArray = rsacryptoServiceProvider.Encrypt(bytes, false);
			return Convert.ToBase64String(inArray);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00004BA8 File Offset: 0x00002DA8
		public string RSAEncrypt(string xmlPublicKey, byte[] EncryptString)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(xmlPublicKey);
			byte[] inArray = rsacryptoServiceProvider.Encrypt(EncryptString, false);
			return Convert.ToBase64String(inArray);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00004BD4 File Offset: 0x00002DD4
		public string RSADecrypt(string xmlPrivateKey, string m_strDecryptString)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(xmlPrivateKey);
			byte[] rgb = Convert.FromBase64String(m_strDecryptString);
			byte[] bytes = rsacryptoServiceProvider.Decrypt(rgb, false);
			return new UnicodeEncoding().GetString(bytes);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004C0C File Offset: 0x00002E0C
		public string RSADecrypt(string xmlPrivateKey, byte[] DecryptString)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(xmlPrivateKey);
			byte[] bytes = rsacryptoServiceProvider.Decrypt(DecryptString, false);
			return new UnicodeEncoding().GetString(bytes);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004C3C File Offset: 0x00002E3C
		public bool GetHash(string m_strSource, ref byte[] HashData)
		{
			HashAlgorithm hashAlgorithm = HashAlgorithm.Create("MD5");
			byte[] bytes = Encoding.GetEncoding("GB2312").GetBytes(m_strSource);
			HashData = hashAlgorithm.ComputeHash(bytes);
			return true;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004C70 File Offset: 0x00002E70
		public bool GetHash(string m_strSource, ref string strHashData)
		{
			HashAlgorithm hashAlgorithm = HashAlgorithm.Create("MD5");
			byte[] bytes = Encoding.GetEncoding("GB2312").GetBytes(m_strSource);
			byte[] inArray = hashAlgorithm.ComputeHash(bytes);
			strHashData = Convert.ToBase64String(inArray);
			return true;
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004CAC File Offset: 0x00002EAC
		public bool GetHash(FileStream objFile, ref byte[] HashData)
		{
			HashAlgorithm hashAlgorithm = HashAlgorithm.Create("MD5");
			HashData = hashAlgorithm.ComputeHash(objFile);
			objFile.Close();
			return true;
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004CD4 File Offset: 0x00002ED4
		public bool GetHash(FileStream objFile, ref string strHashData)
		{
			HashAlgorithm hashAlgorithm = HashAlgorithm.Create("MD5");
			byte[] inArray = hashAlgorithm.ComputeHash(objFile);
			objFile.Close();
			strHashData = Convert.ToBase64String(inArray);
			return true;
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004D04 File Offset: 0x00002F04
		public bool SignatureFormatter(string p_strKeyPrivate, byte[] HashbyteSignature, ref byte[] EncryptedSignatureData)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPrivate);
			RSAPKCS1SignatureFormatter rsapkcs1SignatureFormatter = new RSAPKCS1SignatureFormatter(rsacryptoServiceProvider);
			rsapkcs1SignatureFormatter.SetHashAlgorithm("MD5");
			EncryptedSignatureData = rsapkcs1SignatureFormatter.CreateSignature(HashbyteSignature);
			return true;
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00004D3C File Offset: 0x00002F3C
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

		// Token: 0x060000A2 RID: 162 RVA: 0x00004D7C File Offset: 0x00002F7C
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

		// Token: 0x060000A3 RID: 163 RVA: 0x00004DBC File Offset: 0x00002FBC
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

		// Token: 0x060000A4 RID: 164 RVA: 0x00004E00 File Offset: 0x00003000
		public bool SignatureDeformatter(string p_strKeyPublic, byte[] HashbyteDeformatter, byte[] DeformatterData)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPublic);
			RSAPKCS1SignatureDeformatter rsapkcs1SignatureDeformatter = new RSAPKCS1SignatureDeformatter(rsacryptoServiceProvider);
			rsapkcs1SignatureDeformatter.SetHashAlgorithm("MD5");
			return rsapkcs1SignatureDeformatter.VerifySignature(HashbyteDeformatter, DeformatterData);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00004E3C File Offset: 0x0000303C
		public bool SignatureDeformatter(string p_strKeyPublic, string p_strHashbyteDeformatter, byte[] DeformatterData)
		{
			byte[] rgbHash = Convert.FromBase64String(p_strHashbyteDeformatter);
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPublic);
			RSAPKCS1SignatureDeformatter rsapkcs1SignatureDeformatter = new RSAPKCS1SignatureDeformatter(rsacryptoServiceProvider);
			rsapkcs1SignatureDeformatter.SetHashAlgorithm("MD5");
			return rsapkcs1SignatureDeformatter.VerifySignature(rgbHash, DeformatterData);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00004E7C File Offset: 0x0000307C
		public bool SignatureDeformatter(string p_strKeyPublic, byte[] HashbyteDeformatter, string p_strDeformatterData)
		{
			RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
			rsacryptoServiceProvider.FromXmlString(p_strKeyPublic);
			RSAPKCS1SignatureDeformatter rsapkcs1SignatureDeformatter = new RSAPKCS1SignatureDeformatter(rsacryptoServiceProvider);
			rsapkcs1SignatureDeformatter.SetHashAlgorithm("MD5");
			byte[] rgbSignature = Convert.FromBase64String(p_strDeformatterData);
			return rsapkcs1SignatureDeformatter.VerifySignature(HashbyteDeformatter, rgbSignature);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00004EBC File Offset: 0x000030BC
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
