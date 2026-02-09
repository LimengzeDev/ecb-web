using System;
using System.Threading.Tasks;
using System.Xml.Schema;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x020000D2 RID: 210
	internal abstract class XmlRawWriter : XmlWriter
	{
		// Token: 0x06000911 RID: 2321 RVA: 0x0002053F File Offset: 0x0001E73F
		public override void WriteStartDocument()
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x06000912 RID: 2322 RVA: 0x00020550 File Offset: 0x0001E750
		public override void WriteStartDocument(bool standalone)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x06000913 RID: 2323 RVA: 0x00020561 File Offset: 0x0001E761
		public override void WriteEndDocument()
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x06000914 RID: 2324 RVA: 0x00020572 File Offset: 0x0001E772
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x06000915 RID: 2325 RVA: 0x00020574 File Offset: 0x0001E774
		public override void WriteEndElement()
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x06000916 RID: 2326 RVA: 0x00020585 File Offset: 0x0001E785
		public override void WriteFullEndElement()
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x06000917 RID: 2327 RVA: 0x00020596 File Offset: 0x0001E796
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			if (this.base64Encoder == null)
			{
				this.base64Encoder = new XmlRawWriterBase64Encoder(this);
			}
			this.base64Encoder.Encode(buffer, index, count);
		}

		// Token: 0x06000918 RID: 2328 RVA: 0x000205BA File Offset: 0x0001E7BA
		public override string LookupPrefix(string ns)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x000205CB File Offset: 0x0001E7CB
		public override WriteState WriteState
		{
			get
			{
				throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x0600091A RID: 2330 RVA: 0x000205DC File Offset: 0x0001E7DC
		public override XmlSpace XmlSpace
		{
			get
			{
				throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600091B RID: 2331 RVA: 0x000205ED File Offset: 0x0001E7ED
		public override string XmlLang
		{
			get
			{
				throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
			}
		}

		// Token: 0x0600091C RID: 2332 RVA: 0x000205FE File Offset: 0x0001E7FE
		public override void WriteNmToken(string name)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x0002060F File Offset: 0x0001E80F
		public override void WriteName(string name)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x00020620 File Offset: 0x0001E820
		public override void WriteQualifiedName(string localName, string ns)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x00020631 File Offset: 0x0001E831
		public override void WriteCData(string text)
		{
			this.WriteString(text);
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x0002063A File Offset: 0x0001E83A
		public override void WriteCharEntity(char ch)
		{
			this.WriteString(new string(new char[]
			{
				ch
			}));
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x00020651 File Offset: 0x0001E851
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this.WriteString(new string(new char[]
			{
				lowChar,
				highChar
			}));
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x0002066C File Offset: 0x0001E86C
		public override void WriteWhitespace(string ws)
		{
			this.WriteString(ws);
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x00020675 File Offset: 0x0001E875
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this.WriteString(new string(buffer, index, count));
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x00020685 File Offset: 0x0001E885
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this.WriteString(new string(buffer, index, count));
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x00020695 File Offset: 0x0001E895
		public override void WriteRaw(string data)
		{
			this.WriteString(data);
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x0002069E File Offset: 0x0001E89E
		public override void WriteValue(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			this.WriteString(XmlUntypedConverter.Untyped.ToString(value, this.resolver));
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x000206C5 File Offset: 0x0001E8C5
		public override void WriteValue(string value)
		{
			this.WriteString(value);
		}

		// Token: 0x06000928 RID: 2344 RVA: 0x000206CE File Offset: 0x0001E8CE
		public override void WriteValue(DateTimeOffset value)
		{
			this.WriteString(XmlConvert.ToString(value));
		}

		// Token: 0x06000929 RID: 2345 RVA: 0x000206DC File Offset: 0x0001E8DC
		public override void WriteAttributes(XmlReader reader, bool defattr)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x000206ED File Offset: 0x0001E8ED
		public override void WriteNode(XmlReader reader, bool defattr)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x000206FE File Offset: 0x0001E8FE
		public override void WriteNode(XPathNavigator navigator, bool defattr)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x0600092C RID: 2348 RVA: 0x0002070F File Offset: 0x0001E90F
		// (set) Token: 0x0600092D RID: 2349 RVA: 0x00020717 File Offset: 0x0001E917
		internal virtual IXmlNamespaceResolver NamespaceResolver
		{
			get
			{
				return this.resolver;
			}
			set
			{
				this.resolver = value;
			}
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x00020720 File Offset: 0x0001E920
		internal virtual void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x00020722 File Offset: 0x0001E922
		internal virtual void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x06000930 RID: 2352
		internal abstract void StartElementContent();

		// Token: 0x06000931 RID: 2353 RVA: 0x00020724 File Offset: 0x0001E924
		internal virtual void OnRootElement(ConformanceLevel conformanceLevel)
		{
		}

		// Token: 0x06000932 RID: 2354
		internal abstract void WriteEndElement(string prefix, string localName, string ns);

		// Token: 0x06000933 RID: 2355 RVA: 0x00020726 File Offset: 0x0001E926
		internal virtual void WriteFullEndElement(string prefix, string localName, string ns)
		{
			this.WriteEndElement(prefix, localName, ns);
		}

		// Token: 0x06000934 RID: 2356 RVA: 0x00020731 File Offset: 0x0001E931
		internal virtual void WriteQualifiedName(string prefix, string localName, string ns)
		{
			if (prefix.Length != 0)
			{
				this.WriteString(prefix);
				this.WriteString(":");
			}
			this.WriteString(localName);
		}

		// Token: 0x06000935 RID: 2357
		internal abstract void WriteNamespaceDeclaration(string prefix, string ns);

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000936 RID: 2358 RVA: 0x00020754 File Offset: 0x0001E954
		internal virtual bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000937 RID: 2359 RVA: 0x00020757 File Offset: 0x0001E957
		internal virtual void WriteStartNamespaceDeclaration(string prefix)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x0002075E File Offset: 0x0001E95E
		internal virtual void WriteEndNamespaceDeclaration()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x00020765 File Offset: 0x0001E965
		internal virtual void WriteEndBase64()
		{
			this.base64Encoder.Flush();
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x00020772 File Offset: 0x0001E972
		internal virtual void Close(WriteState currentState)
		{
			this.Close();
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x0002077A File Offset: 0x0001E97A
		public override Task WriteStartDocumentAsync()
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x0002078B File Offset: 0x0001E98B
		public override Task WriteStartDocumentAsync(bool standalone)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x0002079C File Offset: 0x0001E99C
		public override Task WriteEndDocumentAsync()
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x000207AD File Offset: 0x0001E9AD
		public override Task WriteDocTypeAsync(string name, string pubid, string sysid, string subset)
		{
			return AsyncHelper.DoneTask;
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x000207B4 File Offset: 0x0001E9B4
		public override Task WriteEndElementAsync()
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x000207C5 File Offset: 0x0001E9C5
		public override Task WriteFullEndElementAsync()
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x000207D6 File Offset: 0x0001E9D6
		public override Task WriteBase64Async(byte[] buffer, int index, int count)
		{
			if (this.base64Encoder == null)
			{
				this.base64Encoder = new XmlRawWriterBase64Encoder(this);
			}
			return this.base64Encoder.EncodeAsync(buffer, index, count);
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x000207FA File Offset: 0x0001E9FA
		public override Task WriteNmTokenAsync(string name)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0002080B File Offset: 0x0001EA0B
		public override Task WriteNameAsync(string name)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0002081C File Offset: 0x0001EA1C
		public override Task WriteQualifiedNameAsync(string localName, string ns)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0002082D File Offset: 0x0001EA2D
		public override Task WriteCDataAsync(string text)
		{
			return this.WriteStringAsync(text);
		}

		// Token: 0x06000946 RID: 2374 RVA: 0x00020836 File Offset: 0x0001EA36
		public override Task WriteCharEntityAsync(char ch)
		{
			return this.WriteStringAsync(new string(new char[]
			{
				ch
			}));
		}

		// Token: 0x06000947 RID: 2375 RVA: 0x0002084D File Offset: 0x0001EA4D
		public override Task WriteSurrogateCharEntityAsync(char lowChar, char highChar)
		{
			return this.WriteStringAsync(new string(new char[]
			{
				lowChar,
				highChar
			}));
		}

		// Token: 0x06000948 RID: 2376 RVA: 0x00020868 File Offset: 0x0001EA68
		public override Task WriteWhitespaceAsync(string ws)
		{
			return this.WriteStringAsync(ws);
		}

		// Token: 0x06000949 RID: 2377 RVA: 0x00020871 File Offset: 0x0001EA71
		public override Task WriteCharsAsync(char[] buffer, int index, int count)
		{
			return this.WriteStringAsync(new string(buffer, index, count));
		}

		// Token: 0x0600094A RID: 2378 RVA: 0x00020881 File Offset: 0x0001EA81
		public override Task WriteRawAsync(char[] buffer, int index, int count)
		{
			return this.WriteStringAsync(new string(buffer, index, count));
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x00020891 File Offset: 0x0001EA91
		public override Task WriteRawAsync(string data)
		{
			return this.WriteStringAsync(data);
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0002089A File Offset: 0x0001EA9A
		public override Task WriteAttributesAsync(XmlReader reader, bool defattr)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x000208AB File Offset: 0x0001EAAB
		public override Task WriteNodeAsync(XmlReader reader, bool defattr)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x000208BC File Offset: 0x0001EABC
		public override Task WriteNodeAsync(XPathNavigator navigator, bool defattr)
		{
			throw new InvalidOperationException(Res.GetString("Xml_InvalidOperation"));
		}

		// Token: 0x0600094F RID: 2383 RVA: 0x000208CD File Offset: 0x0001EACD
		internal virtual Task WriteXmlDeclarationAsync(XmlStandalone standalone)
		{
			return AsyncHelper.DoneTask;
		}

		// Token: 0x06000950 RID: 2384 RVA: 0x000208D4 File Offset: 0x0001EAD4
		internal virtual Task WriteXmlDeclarationAsync(string xmldecl)
		{
			return AsyncHelper.DoneTask;
		}

		// Token: 0x06000951 RID: 2385 RVA: 0x000208DB File Offset: 0x0001EADB
		internal virtual Task StartElementContentAsync()
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000952 RID: 2386 RVA: 0x000208E2 File Offset: 0x0001EAE2
		internal virtual Task WriteEndElementAsync(string prefix, string localName, string ns)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000953 RID: 2387 RVA: 0x000208E9 File Offset: 0x0001EAE9
		internal virtual Task WriteFullEndElementAsync(string prefix, string localName, string ns)
		{
			return this.WriteEndElementAsync(prefix, localName, ns);
		}

		// Token: 0x06000954 RID: 2388 RVA: 0x000208F4 File Offset: 0x0001EAF4
		internal virtual async Task WriteQualifiedNameAsync(string prefix, string localName, string ns)
		{
			if (prefix.Length != 0)
			{
				await this.WriteStringAsync(prefix).ConfigureAwait(false);
				await this.WriteStringAsync(":").ConfigureAwait(false);
			}
			await this.WriteStringAsync(localName).ConfigureAwait(false);
		}

		// Token: 0x06000955 RID: 2389 RVA: 0x00020949 File Offset: 0x0001EB49
		internal virtual Task WriteNamespaceDeclarationAsync(string prefix, string ns)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000956 RID: 2390 RVA: 0x00020950 File Offset: 0x0001EB50
		internal virtual Task WriteStartNamespaceDeclarationAsync(string prefix)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000957 RID: 2391 RVA: 0x00020957 File Offset: 0x0001EB57
		internal virtual Task WriteEndNamespaceDeclarationAsync()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000958 RID: 2392 RVA: 0x0002095E File Offset: 0x0001EB5E
		internal virtual Task WriteEndBase64Async()
		{
			return this.base64Encoder.FlushAsync();
		}

		// Token: 0x04000332 RID: 818
		protected XmlRawWriterBase64Encoder base64Encoder;

		// Token: 0x04000333 RID: 819
		protected IXmlNamespaceResolver resolver;
	}
}
