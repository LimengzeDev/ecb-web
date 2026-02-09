using System;
using System.Collections.Generic;
using System.Globalization;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Linq
{
	// Token: 0x02000037 RID: 55
	internal class JPath
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x00007C31 File Offset: 0x00005E31
		// (set) Token: 0x060001E4 RID: 484 RVA: 0x00007C39 File Offset: 0x00005E39
		public List<object> Parts { get; private set; }

		// Token: 0x060001E5 RID: 485 RVA: 0x00007C42 File Offset: 0x00005E42
		public JPath(string expression)
		{
			ValidationUtils.ArgumentNotNull(expression, "expression");
			this._expression = expression;
			this.Parts = new List<object>();
			this.ParseMain();
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00007C70 File Offset: 0x00005E70
		private void ParseMain()
		{
			int num = this._currentIndex;
			bool flag = false;
			while (this._currentIndex < this._expression.Length)
			{
				char c = this._expression[this._currentIndex];
				char c2 = c;
				switch (c2)
				{
				case '(':
					goto IL_56;
				case ')':
					goto IL_94;
				default:
					if (c2 != '.')
					{
						switch (c2)
						{
						case '[':
							goto IL_56;
						case ']':
							goto IL_94;
						}
						if (flag)
						{
							throw new JsonException("Unexpected character following indexer: " + c);
						}
					}
					else
					{
						if (this._currentIndex > num)
						{
							string item = this._expression.Substring(num, this._currentIndex - num);
							this.Parts.Add(item);
						}
						num = this._currentIndex + 1;
						flag = false;
					}
					break;
				}
				IL_FC:
				this._currentIndex++;
				continue;
				IL_56:
				if (this._currentIndex > num)
				{
					string item2 = this._expression.Substring(num, this._currentIndex - num);
					this.Parts.Add(item2);
				}
				this.ParseIndexer(c);
				num = this._currentIndex + 1;
				flag = true;
				goto IL_FC;
				IL_94:
				throw new JsonException("Unexpected character while parsing path: " + c);
			}
			if (this._currentIndex > num)
			{
				string item3 = this._expression.Substring(num, this._currentIndex - num);
				this.Parts.Add(item3);
			}
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x00007DCC File Offset: 0x00005FCC
		private void ParseIndexer(char indexerOpenChar)
		{
			this._currentIndex++;
			char c = (indexerOpenChar == '[') ? ']' : ')';
			int currentIndex = this._currentIndex;
			int num = 0;
			bool flag = false;
			while (this._currentIndex < this._expression.Length)
			{
				char c2 = this._expression[this._currentIndex];
				if (char.IsDigit(c2))
				{
					num++;
					this._currentIndex++;
				}
				else
				{
					if (c2 == c)
					{
						flag = true;
						break;
					}
					throw new JsonException("Unexpected character while parsing path indexer: " + c2);
				}
			}
			if (!flag)
			{
				throw new JsonException("Path ended with open indexer. Expected " + c);
			}
			if (num == 0)
			{
				throw new JsonException("Empty path indexer.");
			}
			string value = this._expression.Substring(currentIndex, num);
			this.Parts.Add(Convert.ToInt32(value, CultureInfo.InvariantCulture));
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00007EB8 File Offset: 0x000060B8
		internal JToken Evaluate(JToken root, bool errorWhenNoMatch)
		{
			JToken jtoken = root;
			foreach (object obj in this.Parts)
			{
				string text = obj as string;
				if (text != null)
				{
					JObject jobject = jtoken as JObject;
					if (jobject != null)
					{
						jtoken = jobject[text];
						if (jtoken == null && errorWhenNoMatch)
						{
							throw new JsonException("Property '{0}' does not exist on JObject.".FormatWith(CultureInfo.InvariantCulture, text));
						}
					}
					else
					{
						if (errorWhenNoMatch)
						{
							throw new JsonException("Property '{0}' not valid on {1}.".FormatWith(CultureInfo.InvariantCulture, text, jtoken.GetType().Name));
						}
						return null;
					}
				}
				else
				{
					int num = (int)obj;
					JArray jarray = jtoken as JArray;
					JConstructor jconstructor = jtoken as JConstructor;
					if (jarray != null)
					{
						if (jarray.Count <= num)
						{
							if (errorWhenNoMatch)
							{
								throw new IndexOutOfRangeException("Index {0} outside the bounds of JArray.".FormatWith(CultureInfo.InvariantCulture, num));
							}
							return null;
						}
						else
						{
							jtoken = jarray[num];
						}
					}
					else if (jconstructor != null)
					{
						if (jconstructor.Count <= num)
						{
							if (errorWhenNoMatch)
							{
								throw new IndexOutOfRangeException("Index {0} outside the bounds of JConstructor.".FormatWith(CultureInfo.InvariantCulture, num));
							}
							return null;
						}
						else
						{
							jtoken = jconstructor[num];
						}
					}
					else
					{
						if (errorWhenNoMatch)
						{
							throw new JsonException("Index {0} not valid on {1}.".FormatWith(CultureInfo.InvariantCulture, num, jtoken.GetType().Name));
						}
						return null;
					}
				}
			}
			return jtoken;
		}

		// Token: 0x040000C9 RID: 201
		private readonly string _expression;

		// Token: 0x040000CA RID: 202
		private int _currentIndex;
	}
}
