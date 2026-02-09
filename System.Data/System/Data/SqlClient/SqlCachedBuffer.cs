using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security;
using System.Security.Permissions;
using System.Xml;

namespace System.Data.SqlClient
{
	// Token: 0x020001AD RID: 429
	internal sealed class SqlCachedBuffer : INullable
	{
		// Token: 0x06001924 RID: 6436 RVA: 0x000B3040 File Offset: 0x000B2440
		private SqlCachedBuffer()
		{
		}

		// Token: 0x06001925 RID: 6437 RVA: 0x000B3054 File Offset: 0x000B2454
		private SqlCachedBuffer(List<byte[]> cachedBytes)
		{
			this._cachedBytes = cachedBytes;
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06001926 RID: 6438 RVA: 0x000B3070 File Offset: 0x000B2470
		internal List<byte[]> CachedBytes
		{
			get
			{
				return this._cachedBytes;
			}
		}

		// Token: 0x06001927 RID: 6439 RVA: 0x000B3084 File Offset: 0x000B2484
		internal static bool TryCreate(SqlMetaDataPriv metadata, TdsParser parser, TdsParserStateObject stateObj, out SqlCachedBuffer buffer)
		{
			int num = 0;
			List<byte[]> list = new List<byte[]>();
			buffer = null;
			ulong num2;
			if (!parser.TryPlpBytesLeft(stateObj, out num2))
			{
				return false;
			}
			while (num2 != 0UL)
			{
				do
				{
					num = ((num2 > 2048UL) ? 2048 : ((int)num2));
					byte[] array = new byte[num];
					if (!stateObj.TryReadPlpBytes(ref array, 0, num, out num))
					{
						return false;
					}
					if (list.Count == 0)
					{
						SqlCachedBuffer.AddByteOrderMark(array, list);
					}
					list.Add(array);
					num2 -= (ulong)((long)num);
				}
				while (num2 > 0UL);
				if (!parser.TryPlpBytesLeft(stateObj, out num2))
				{
					return false;
				}
				if (num2 <= 0UL)
				{
					break;
				}
			}
			buffer = new SqlCachedBuffer(list);
			return true;
		}

		// Token: 0x06001928 RID: 6440 RVA: 0x000B3114 File Offset: 0x000B2514
		private static void AddByteOrderMark(byte[] byteArr, List<byte[]> cachedBytes)
		{
			if (byteArr.Length < 2 || byteArr[0] != 223 || byteArr[1] != 255)
			{
				cachedBytes.Add(TdsEnums.XMLUNICODEBOMBYTES);
			}
		}

		// Token: 0x06001929 RID: 6441 RVA: 0x000B3148 File Offset: 0x000B2548
		internal Stream ToStream()
		{
			return new SqlCachedStream(this);
		}

		// Token: 0x0600192A RID: 6442 RVA: 0x000B315C File Offset: 0x000B255C
		public override string ToString()
		{
			if (this.IsNull)
			{
				throw new SqlNullValueException();
			}
			if (this._cachedBytes.Count == 0)
			{
				return string.Empty;
			}
			SqlXml sqlXml = new SqlXml(this.ToStream());
			return sqlXml.Value;
		}

		// Token: 0x0600192B RID: 6443 RVA: 0x000B319C File Offset: 0x000B259C
		internal SqlString ToSqlString()
		{
			if (this.IsNull)
			{
				return SqlString.Null;
			}
			string data = this.ToString();
			return new SqlString(data);
		}

		// Token: 0x0600192C RID: 6444 RVA: 0x000B31C4 File Offset: 0x000B25C4
		internal SqlXml ToSqlXml()
		{
			return new SqlXml(this.ToStream());
		}

		// Token: 0x0600192D RID: 6445 RVA: 0x000B31E0 File Offset: 0x000B25E0
		[MethodImpl(MethodImplOptions.NoInlining)]
		internal XmlReader ToXmlReader()
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ConformanceLevel = ConformanceLevel.Fragment;
			MethodInfo method = typeof(XmlReader).GetMethod("CreateSqlReader", BindingFlags.Static | BindingFlags.NonPublic);
			object[] array = new object[3];
			array[0] = this.ToStream();
			array[1] = xmlReaderSettings;
			object[] parameters = array;
			new ReflectionPermission(ReflectionPermissionFlag.MemberAccess).Assert();
			XmlReader result;
			try
			{
				result = (XmlReader)method.Invoke(null, parameters);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x0600192E RID: 6446 RVA: 0x000B3264 File Offset: 0x000B2664
		public bool IsNull
		{
			get
			{
				return this._cachedBytes == null;
			}
		}

		// Token: 0x04000EF9 RID: 3833
		public static readonly SqlCachedBuffer Null = new SqlCachedBuffer();

		// Token: 0x04000EFA RID: 3834
		private const int _maxChunkSize = 2048;

		// Token: 0x04000EFB RID: 3835
		private List<byte[]> _cachedBytes;
	}
}
