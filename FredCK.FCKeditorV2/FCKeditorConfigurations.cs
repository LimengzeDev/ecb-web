using System;
using System.Collections;
using System.Runtime.Serialization;
using System.Text;

namespace FredCK.FCKeditorV2
{
	// Token: 0x02000006 RID: 6
	[Serializable]
	public class FCKeditorConfigurations : ISerializable
	{
		// Token: 0x06000015 RID: 21 RVA: 0x00002DE9 File Offset: 0x00001DE9
		internal FCKeditorConfigurations()
		{
			this._Configs = new Hashtable();
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002DFC File Offset: 0x00001DFC
		protected FCKeditorConfigurations(SerializationInfo info, StreamingContext context)
		{
			this._Configs = (Hashtable)info.GetValue("ConfigTable", typeof(Hashtable));
		}

		// Token: 0x17000003 RID: 3
		public string this[string configurationName]
		{
			get
			{
				if (this._Configs.ContainsKey(configurationName))
				{
					return (string)this._Configs[configurationName];
				}
				return null;
			}
			set
			{
				this._Configs[configurationName] = value;
			}
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002E58 File Offset: 0x00001E58
		internal string GetHiddenFieldString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (object obj in this._Configs)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("&amp;");
				}
				stringBuilder.AppendFormat("{0}={1}", this.EncodeConfig(dictionaryEntry.Key.ToString()), this.EncodeConfig(dictionaryEntry.Value.ToString()));
			}
			if (!this._Configs.Contains("HtmlEncodeOutput"))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append("&amp;");
				}
				stringBuilder.Append("HtmlEncodeOutput=true");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002F30 File Offset: 0x00001F30
		private string EncodeConfig(string valueToEncode)
		{
			string text = valueToEncode.Replace("&", "%26");
			text = text.Replace("=", "%3D");
			return text.Replace("\"", "%22");
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002F71 File Offset: 0x00001F71
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			info.AddValue("ConfigTable", this._Configs);
		}

		// Token: 0x0400000D RID: 13
		private Hashtable _Configs;
	}
}
