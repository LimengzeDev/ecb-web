using System;
using System.Configuration.Internal;
using System.Globalization;
using System.IO;
using System.Runtime.Serialization;
using System.Security;
using System.Security.Permissions;
using System.Xml;

namespace System.Configuration
{
	// Token: 0x02000081 RID: 129
	[Serializable]
	public class ConfigurationException : SystemException
	{
		// Token: 0x0600050E RID: 1294 RVA: 0x00021138 File Offset: 0x0001F338
		private void Init(string filename, int line)
		{
			base.HResult = -2146232062;
			this._filename = filename;
			this._line = line;
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00021153 File Offset: 0x0001F353
		protected ConfigurationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
			this.Init(info.GetString("filename"), info.GetInt32("line"));
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x00021179 File Offset: 0x0001F379
		[Obsolete("This class is obsolete, to create a new exception create a System.Configuration!System.Configuration.ConfigurationErrorsException")]
		public ConfigurationException() : this(null, null, null, 0)
		{
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00021185 File Offset: 0x0001F385
		[Obsolete("This class is obsolete, to create a new exception create a System.Configuration!System.Configuration.ConfigurationErrorsException")]
		public ConfigurationException(string message) : this(message, null, null, 0)
		{
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x00021191 File Offset: 0x0001F391
		[Obsolete("This class is obsolete, to create a new exception create a System.Configuration!System.Configuration.ConfigurationErrorsException")]
		public ConfigurationException(string message, Exception inner) : this(message, inner, null, 0)
		{
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0002119D File Offset: 0x0001F39D
		[Obsolete("This class is obsolete, to create a new exception create a System.Configuration!System.Configuration.ConfigurationErrorsException")]
		public ConfigurationException(string message, XmlNode node) : this(message, null, ConfigurationException.GetUnsafeXmlNodeFilename(node), ConfigurationException.GetXmlNodeLineNumber(node))
		{
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x000211B3 File Offset: 0x0001F3B3
		[Obsolete("This class is obsolete, to create a new exception create a System.Configuration!System.Configuration.ConfigurationErrorsException")]
		public ConfigurationException(string message, Exception inner, XmlNode node) : this(message, inner, ConfigurationException.GetUnsafeXmlNodeFilename(node), ConfigurationException.GetXmlNodeLineNumber(node))
		{
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x000211C9 File Offset: 0x0001F3C9
		[Obsolete("This class is obsolete, to create a new exception create a System.Configuration!System.Configuration.ConfigurationErrorsException")]
		public ConfigurationException(string message, string filename, int line) : this(message, null, filename, line)
		{
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x000211D5 File Offset: 0x0001F3D5
		[Obsolete("This class is obsolete, to create a new exception create a System.Configuration!System.Configuration.ConfigurationErrorsException")]
		public ConfigurationException(string message, Exception inner, string filename, int line) : base(message, inner)
		{
			this.Init(filename, line);
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x000211E8 File Offset: 0x0001F3E8
		[SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
			info.AddValue("filename", this._filename);
			info.AddValue("line", this._line);
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000518 RID: 1304 RVA: 0x00021214 File Offset: 0x0001F414
		public override string Message
		{
			get
			{
				string filename = this.Filename;
				if (!string.IsNullOrEmpty(filename))
				{
					if (this.Line != 0)
					{
						return string.Concat(new string[]
						{
							this.BareMessage,
							" (",
							filename,
							" line ",
							this.Line.ToString(CultureInfo.InvariantCulture),
							")"
						});
					}
					return this.BareMessage + " (" + filename + ")";
				}
				else
				{
					if (this.Line != 0)
					{
						return this.BareMessage + " (line " + this.Line.ToString("G", CultureInfo.InvariantCulture) + ")";
					}
					return this.BareMessage;
				}
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000519 RID: 1305 RVA: 0x000212D2 File Offset: 0x0001F4D2
		public virtual string BareMessage
		{
			get
			{
				return base.Message;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600051A RID: 1306 RVA: 0x000212DA File Offset: 0x0001F4DA
		public virtual string Filename
		{
			get
			{
				return ConfigurationException.SafeFilename(this._filename);
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600051B RID: 1307 RVA: 0x000212E7 File Offset: 0x0001F4E7
		public virtual int Line
		{
			get
			{
				return this._line;
			}
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x000212EF File Offset: 0x0001F4EF
		[Obsolete("This class is obsolete, use System.Configuration!System.Configuration.ConfigurationErrorsException.GetFilename instead")]
		public static string GetXmlNodeFilename(XmlNode node)
		{
			return ConfigurationException.SafeFilename(ConfigurationException.GetUnsafeXmlNodeFilename(node));
		}

		// Token: 0x0600051D RID: 1309 RVA: 0x000212FC File Offset: 0x0001F4FC
		[Obsolete("This class is obsolete, use System.Configuration!System.Configuration.ConfigurationErrorsException.GetLinenumber instead")]
		public static int GetXmlNodeLineNumber(XmlNode node)
		{
			IConfigErrorInfo configErrorInfo = node as IConfigErrorInfo;
			if (configErrorInfo != null)
			{
				return configErrorInfo.LineNumber;
			}
			return 0;
		}

		// Token: 0x0600051E RID: 1310 RVA: 0x0002131C File Offset: 0x0001F51C
		[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.PathDiscovery)]
		private static string FullPathWithAssert(string filename)
		{
			string result = null;
			try
			{
				result = Path.GetFullPath(filename);
			}
			catch
			{
			}
			return result;
		}

		// Token: 0x0600051F RID: 1311 RVA: 0x00021348 File Offset: 0x0001F548
		internal static string SafeFilename(string filename)
		{
			if (string.IsNullOrEmpty(filename))
			{
				return filename;
			}
			if (filename.StartsWith("http:", StringComparison.OrdinalIgnoreCase))
			{
				return filename;
			}
			try
			{
				if (!Path.IsPathRooted(filename))
				{
					return filename;
				}
			}
			catch
			{
				return null;
			}
			try
			{
				string fullPath = Path.GetFullPath(filename);
			}
			catch (SecurityException)
			{
				try
				{
					string path = ConfigurationException.FullPathWithAssert(filename);
					filename = Path.GetFileName(path);
				}
				catch
				{
					filename = null;
				}
			}
			catch
			{
				filename = null;
			}
			return filename;
		}

		// Token: 0x06000520 RID: 1312 RVA: 0x000213E4 File Offset: 0x0001F5E4
		private static string GetUnsafeXmlNodeFilename(XmlNode node)
		{
			IConfigErrorInfo configErrorInfo = node as IConfigErrorInfo;
			if (configErrorInfo != null)
			{
				return configErrorInfo.Filename;
			}
			return string.Empty;
		}

		// Token: 0x04000C14 RID: 3092
		private const string HTTP_PREFIX = "http:";

		// Token: 0x04000C15 RID: 3093
		private string _filename;

		// Token: 0x04000C16 RID: 3094
		private int _line;
	}
}
