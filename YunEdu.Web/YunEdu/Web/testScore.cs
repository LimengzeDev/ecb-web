using System;
using System.Data;
using System.IO;
using System.Net;
using System.Text;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;
using HtmlAgilityPack;
using YunEdu.BLL;
using YunEdu.Model;

namespace YunEdu.Web
{
	// Token: 0x02000229 RID: 553
	public class testScore : Page
	{
		// Token: 0x06001054 RID: 4180 RVA: 0x0014F2FA File Offset: 0x0014D4FA
		protected void Page_Load(object sender, EventArgs e)
		{
		}

		// Token: 0x06001055 RID: 4181 RVA: 0x0014F2FC File Offset: 0x0014D4FC
		protected void Button1_Click(object sender, EventArgs e)
		{
			string url = "http://gkcf.jxedu.gov.cn/cjcx/LqQuerySelvet";
			string format = "dmlx=1&va=UKywzivX&year=1736&send=914105&ct=1&code={0}&sfzh={1}&yzm=4KVDAY&action.x=37&action.y=9";
			YunEdu.BLL.ExamScore examScore = new YunEdu.BLL.ExamScore();
			DataSet list = examScore.GetList(0, " flag=0 and isnull(考生号无前缀,'')<>'' and isnull(身份证尾号,'')<>'' ", " 编号 ");
			if (list != null && list.Tables.Count > 0)
			{
				DataTable dataTable = list.Tables[0];
				if (dataTable != null && dataTable.Rows.Count > 0)
				{
					foreach (object obj in dataTable.Rows)
					{
						DataRow dataRow = (DataRow)obj;
						string text = this.HttpPost(url, string.Format(format, dataRow["考生号无前缀"].ToString(), dataRow["身份证尾号"].ToString()));
						if (!string.IsNullOrWhiteSpace(text))
						{
							HtmlDocument htmlDocument = new HtmlDocument();
							htmlDocument.LoadHtml(text);
							string 考生号有前缀 = "";
							string 准考证号 = "";
							string s = "0";
							string s2 = "0";
							string s3 = "0";
							string s4 = "0";
							string s5 = "0";
							string s6 = "0";
							string s7 = "0";
							string s8 = "0";
							string s9 = "0";
							string 排名备注 = "";
							string 录取备注 = "";
							string 录取状态 = "";
							string 计划性质名称 = "";
							string 录取专业 = "";
							string 录取批次 = "";
							string 录取科类 = "";
							string text2 = "";
							string 院校代号 = "";
							string 录取院校 = "";
							HtmlNode documentNode = htmlDocument.DocumentNode;
							HtmlNodeCollection htmlNodeCollection = documentNode.SelectNodes("//tr[@class='text']|//td[@class='text']|//span[@class='text']");
							HtmlNodeCollection htmlNodeCollection2 = documentNode.SelectNodes("//tr[@height='60']");
							if (htmlNodeCollection2.Count > 1)
							{
								排名备注 = string.Format("<table>{0}</table>", htmlNodeCollection2[0].OuterHtml);
								录取备注 = string.Format("<table>{0}</table>", htmlNodeCollection2[1].OuterHtml);
							}
							if (htmlNodeCollection.Count > 0)
							{
								for (int i = 0; i < htmlNodeCollection.Count; i++)
								{
									HtmlNode htmlNode = htmlNodeCollection[i];
									if (htmlNode.HasChildNodes && htmlNode.ChildNodes.Count > 1)
									{
										HtmlNodeCollection childNodes = htmlNode.ChildNodes;
										HtmlNode htmlNode2 = childNodes[1];
										if (htmlNode2.InnerText.Contains("分"))
										{
											s5 = htmlNode2.InnerText.TrimEnd(new char[]
											{
												'分'
											});
										}
										HtmlNode htmlNode3 = childNodes[3];
										if (htmlNode3.InnerText.Contains("分"))
										{
											s6 = htmlNode3.InnerText.TrimEnd(new char[]
											{
												'分'
											});
										}
										HtmlNode htmlNode4 = childNodes[5];
										if (htmlNode4.InnerText.Contains("分"))
										{
											s7 = htmlNode4.InnerText.TrimEnd(new char[]
											{
												'分'
											});
										}
										HtmlNode htmlNode5 = childNodes[7];
										if (htmlNode5.InnerText.Contains("分"))
										{
											s8 = htmlNode5.InnerText.TrimEnd(new char[]
											{
												'分'
											});
										}
										HtmlNode htmlNode6 = childNodes[9];
										if (htmlNode6.InnerText.Contains("分"))
										{
											s9 = htmlNode6.InnerText.TrimEnd(new char[]
											{
												'分'
											});
										}
									}
									else if (!string.IsNullOrWhiteSpace(htmlNode.InnerText))
									{
										string[] array = htmlNode.InnerText.Split(new char[]
										{
											'：'
										});
										if (array[0] == "考 生 号")
										{
											考生号有前缀 = array[1];
										}
										if (array[0] == "准考证号")
										{
											准考证号 = array[1];
										}
										if (array[0] == "本科总分(含加分)")
										{
											s = array[1];
										}
										if (array[0] == "专科总分(含加分)")
										{
											s2 = array[1];
										}
										if (array[0] == "本科排名")
										{
											s3 = array[1];
										}
										if (array[0] == "专科排名")
										{
											s4 = array[1];
										}
										if (array[0] == "录取状态")
										{
											录取状态 = array[1];
										}
										if (array[0] == "计划性质名称")
										{
											计划性质名称 = array[1];
										}
										if (array[0] == "录取专业")
										{
											录取专业 = array[1];
										}
										if (array[0] == "录取批次")
										{
											录取批次 = array[1];
										}
										if (array[0] == "录取科类")
										{
											录取科类 = array[1];
										}
										if (array[0] == "录取时间")
										{
											text2 = array[1];
										}
										if (array[0] == "院校代号(省标)")
										{
											院校代号 = array[1];
										}
										if (array[0] == "录取院校")
										{
											录取院校 = array[1];
										}
									}
								}
							}
							YunEdu.Model.ExamScore model = examScore.GetModel(dataRow["考生号无前缀"].ToString(), dataRow["身份证尾号"].ToString());
							if (model != null)
							{
								model.语文 = new decimal?(decimal.Parse(s5));
								model.数学 = new decimal?(decimal.Parse(s6));
								model.外语 = new decimal?(decimal.Parse(s7));
								model.综合 = new decimal?(decimal.Parse(s8));
								model.技术 = new decimal?(decimal.Parse(s9));
								model.本科总分 = new decimal?(decimal.Parse(s));
								model.本科排名 = new int?(int.Parse(s3));
								model.专科总分 = new decimal?(decimal.Parse(s2));
								model.专科排名 = new int?(int.Parse(s4));
								model.考生号有前缀 = 考生号有前缀;
								model.准考证号 = 准考证号;
								model.排名备注 = 排名备注;
								model.录取备注 = 录取备注;
								model.录取状态 = 录取状态;
								model.计划性质名称 = 计划性质名称;
								model.录取专业 = 录取专业;
								model.录取批次 = 录取批次;
								model.录取科类 = 录取科类;
								if (!string.IsNullOrWhiteSpace(text2))
								{
									model.录取时间 = new DateTime?(DateTime.Parse(text2));
								}
								model.院校代号 = 院校代号;
								model.录取院校 = 录取院校;
								model.flag = 1;
								examScore.Update(model);
							}
						}
					}
					base.Response.Write("所有成绩抓取完毕！");
				}
			}
		}

		// Token: 0x06001056 RID: 4182 RVA: 0x0014F990 File Offset: 0x0014DB90
		public string HttpGet(string Url, string postDataStr)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(Url + ((postDataStr == "") ? "" : "?") + postDataStr);
			httpWebRequest.Method = "GET";
			httpWebRequest.ContentType = "text/html;charset=UTF-8";
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			Stream responseStream = httpWebResponse.GetResponseStream();
			StreamReader streamReader = new StreamReader(responseStream, Encoding.UTF8);
			string result = streamReader.ReadToEnd();
			streamReader.Close();
			responseStream.Close();
			return result;
		}

		// Token: 0x06001057 RID: 4183 RVA: 0x0014FA14 File Offset: 0x0014DC14
		public string HttpPost(string Url, string postDataStr)
		{
			HttpWebRequest httpWebRequest = (HttpWebRequest)WebRequest.Create(Url);
			httpWebRequest.KeepAlive = false;
			httpWebRequest.Method = "POST";
			httpWebRequest.ContentType = "application/x-www-form-urlencoded;charset=GBK";
			byte[] bytes = Encoding.ASCII.GetBytes(postDataStr);
			httpWebRequest.ContentLength = (long)Encoding.ASCII.GetBytes(postDataStr).Length;
			using (Stream requestStream = httpWebRequest.GetRequestStream())
			{
				requestStream.Write(bytes, 0, bytes.Length);
				requestStream.Flush();
				requestStream.Close();
			}
			HttpWebResponse httpWebResponse = (HttpWebResponse)httpWebRequest.GetResponse();
			StreamReader streamReader = new StreamReader(httpWebResponse.GetResponseStream(), Encoding.GetEncoding("GBK"));
			string result = streamReader.ReadToEnd();
			streamReader.Close();
			httpWebResponse.Close();
			return result;
		}

		// Token: 0x04001FFC RID: 8188
		protected HtmlForm form1;

		// Token: 0x04001FFD RID: 8189
		protected Button Button1;
	}
}
