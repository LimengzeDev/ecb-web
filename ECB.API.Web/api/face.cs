using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using Baidu.Aip.Face;
using Newtonsoft.Json.Linq;

namespace ECB.API.Web.api
{
	// Token: 0x0200008A RID: 138
	public class face : IHttpHandler
	{
		// Token: 0x0600054A RID: 1354 RVA: 0x00084638 File Offset: 0x00082838
		public void ProcessRequest(HttpContext context)
		{
			this.baidu_client = new Face(this.API_KEY, this.SECRET_KEY);
			this.baidu_client.Timeout = 60000;
			string text = context.Request.QueryString["action"];
			string text2 = text;
			switch (text2)
			{
			case "Detect":
				this.Detect(context);
				break;
			case "Search":
				this.Search(context);
				break;
			case "SearchMulti":
				this.SearchMulti(context);
				break;
			case "UserAdd":
				this.UserAdd(context);
				break;
			case "UserAddPlus":
				this.UserAddPlus(context);
				break;
			case "UserUpdate":
				this.UserUpdate(context);
				break;
			case "UserDelete":
				this.UserDelete(context);
				break;
			case "UserCopy":
				this.UserCopy(context);
				break;
			case "UserGet":
				this.UserGet(context);
				break;
			case "FaceDelete":
				this.FaceDelete(context);
				break;
			case "FaceGetlist":
				this.FaceGetlist(context);
				break;
			case "GroupGetusers":
				this.GroupGetusers(context);
				break;
			case "GroupAdd":
				this.GroupAdd(context);
				break;
			case "GroupDelete":
				this.GroupDelete(context);
				break;
			case "GroupGetlist":
				this.GroupGetlist(context);
				break;
			case "PersonVerify":
				this.PersonVerify(context);
				break;
			case "FaceMatch":
				this.FaceMatch(context);
				break;
			case "LiveFaceverify":
				this.LiveFaceverify(context);
				break;
			case "VideoSessioncode":
				this.VideoSessioncode(context);
				break;
			}
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x000848FC File Offset: 0x00082AFC
		public void Detect(HttpContext context)
		{
			try
			{
				string imageType = "BASE64";
				string image = context.Request.Form["face"];
				string value = context.Request.Form["face_field"];
				string value2 = context.Request.Form["max_face_num"];
				string value3 = context.Request.Form["face_type"];
				if (string.IsNullOrWhiteSpace(value2))
				{
					value2 = "1";
				}
				if (string.IsNullOrWhiteSpace(value3))
				{
					value3 = "LIVE";
				}
				Dictionary<string, object> options = new Dictionary<string, object>
				{
					{
						"face_field",
						value
					},
					{
						"max_face_num",
						value2
					},
					{
						"face_type",
						value3
					}
				};
				string s = this.baidu_client.Detect(image, imageType, options).ToString();
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00084A20 File Offset: 0x00082C20
		public void Search(HttpContext context)
		{
			try
			{
				string imageType = "BASE64";
				string image = context.Request.Form["face"];
				string text = context.Request.Form["groupIdList"];
				string value = context.Request.Form["quality_control"];
				string value2 = context.Request.Form["liveness_control"];
				string text2 = context.Request.Form["user_id"];
				if (!string.IsNullOrWhiteSpace(text2))
				{
					text2 = text2.Replace("-", "_").ToLower();
				}
				string value3 = context.Request.Form["max_user_num"];
				if (string.IsNullOrWhiteSpace(text))
				{
					text = "xueyun";
				}
				if (string.IsNullOrWhiteSpace(value))
				{
					value = "NORMAL";
				}
				if (string.IsNullOrWhiteSpace(value2))
				{
					value2 = "HIGH";
				}
				if (string.IsNullOrWhiteSpace(value3))
				{
					value3 = "1";
				}
				Dictionary<string, object> options = new Dictionary<string, object>
				{
					{
						"quality_control",
						value
					},
					{
						"liveness_control",
						value2
					},
					{
						"user_id",
						text2
					},
					{
						"max_user_num",
						value3
					}
				};
				string s = this.baidu_client.Search(image, imageType, text, options).ToString();
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00084BE0 File Offset: 0x00082DE0
		public void SearchMulti(HttpContext context)
		{
			try
			{
				string imageType = "BASE64";
				string image = context.Request.Form["face"];
				string text = context.Request.Form["groupIdList"];
				string value = context.Request.Form["max_face_num"];
				string value2 = context.Request.Form["match_threshold"];
				string value3 = context.Request.Form["quality_control"];
				string value4 = context.Request.Form["liveness_control"];
				string text2 = context.Request.Form["user_id"];
				if (!string.IsNullOrWhiteSpace(text2))
				{
					text2 = text2.Replace("-", "_").ToLower();
				}
				string value5 = context.Request.Form["max_user_num"];
				if (string.IsNullOrWhiteSpace(text))
				{
					text = "xueyun";
				}
				if (string.IsNullOrWhiteSpace(value))
				{
					value = "1";
				}
				if (string.IsNullOrWhiteSpace(value2))
				{
					value2 = "80";
				}
				if (string.IsNullOrWhiteSpace(value3))
				{
					value3 = "LOW";
				}
				if (string.IsNullOrWhiteSpace(value4))
				{
					value4 = "HIGH";
				}
				if (string.IsNullOrWhiteSpace(value5))
				{
					value5 = "1";
				}
				Dictionary<string, object> options = new Dictionary<string, object>
				{
					{
						"max_face_num",
						value
					},
					{
						"match_threshold",
						value2
					},
					{
						"quality_control",
						value3
					},
					{
						"liveness_control",
						value4
					},
					{
						"user_id",
						text2
					},
					{
						"max_user_num",
						value5
					}
				};
				string s = this.baidu_client.SearchMulti(image, imageType, text, options).ToString();
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00084E18 File Offset: 0x00083018
		public void UserAdd(HttpContext context)
		{
			try
			{
				string imageType = "BASE64";
				string image = context.Request.Form["face"];
				string text = context.Request.Form["groupId"];
				string text2 = context.Request.Form["userId"];
				string value = context.Request.Form["user_info"];
				string value2 = context.Request.Form["quality_control"];
				string value3 = context.Request.Form["liveness_control"];
				if (string.IsNullOrWhiteSpace(text))
				{
					text = "xueyun";
				}
				if (string.IsNullOrWhiteSpace(value2))
				{
					value2 = "NORMAL";
				}
				if (string.IsNullOrWhiteSpace(value3))
				{
					value3 = "HIGH";
				}
				text2 = text2.Replace("-", "_").ToLower();
				Dictionary<string, object> options = new Dictionary<string, object>
				{
					{
						"user_info",
						value
					},
					{
						"quality_control",
						value2
					},
					{
						"liveness_control",
						value3
					}
				};
				string s = this.baidu_client.UserAdd(image, imageType, text, text2, options).ToString();
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00084FA4 File Offset: 0x000831A4
		public void UserAddPlus(HttpContext context)
		{
			try
			{
				string imageType = "BASE64";
				string image = context.Request.Form["face"];
				string text = context.Request.Form["groupId"];
				string text2 = context.Request.Form["userId"];
				string value = context.Request.Form["user_info"];
				string value2 = context.Request.Form["quality_control"];
				string value3 = context.Request.Form["liveness_control"];
				if (string.IsNullOrWhiteSpace(text))
				{
					text = "xueyun";
				}
				if (string.IsNullOrWhiteSpace(value2))
				{
					value2 = "NORMAL";
				}
				if (string.IsNullOrWhiteSpace(value3))
				{
					value3 = "HIGH";
				}
				text2 = text2.Replace("-", "_").ToLower();
				Dictionary<string, object> options = new Dictionary<string, object>
				{
					{
						"user_info",
						value
					},
					{
						"quality_control",
						value2
					},
					{
						"liveness_control",
						value3
					}
				};
				string s = this.baidu_client.UserAdd(image, imageType, text, text2, options).ToString();
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x00085130 File Offset: 0x00083330
		public void UserUpdate(HttpContext context)
		{
			try
			{
				string imageType = "BASE64";
				string image = context.Request.Form["face"];
				string text = context.Request.Form["groupId"];
				string text2 = context.Request.Form["userId"];
				string value = context.Request.Form["user_info"];
				string value2 = context.Request.Form["quality_control"];
				string value3 = context.Request.Form["liveness_control"];
				if (string.IsNullOrWhiteSpace(text))
				{
					text = "xueyun";
				}
				if (string.IsNullOrWhiteSpace(value2))
				{
					value2 = "NORMAL";
				}
				if (string.IsNullOrWhiteSpace(value3))
				{
					value3 = "HIGH";
				}
				if (!string.IsNullOrWhiteSpace(text2))
				{
					text2 = text2.Replace("-", "_").ToLower();
				}
				Dictionary<string, object> options = new Dictionary<string, object>
				{
					{
						"user_info",
						value
					},
					{
						"quality_control",
						value2
					},
					{
						"liveness_control",
						value3
					}
				};
				string s = this.baidu_client.UserUpdate(image, imageType, text, text2, options).ToString();
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x000852C8 File Offset: 0x000834C8
		public void FaceDelete(HttpContext context)
		{
			try
			{
				string groupId = context.Request.Form["groupId"];
				string text = context.Request.Form["userId"];
				string faceToken = context.Request.Form["faceToken"];
				if (!string.IsNullOrWhiteSpace(text))
				{
					text = text.Replace("-", "_").ToLower();
				}
				string s = this.baidu_client.FaceDelete(text, groupId, faceToken, null).ToString();
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x0008538C File Offset: 0x0008358C
		public void UserGet(HttpContext context)
		{
			try
			{
				string groupId = context.Request.Form["groupId"];
				string text = context.Request.Form["userId"];
				if (!string.IsNullOrWhiteSpace(text))
				{
					text = text.Replace("-", "_").ToLower();
				}
				string s = this.baidu_client.UserGet(text, groupId, null).ToString();
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00085438 File Offset: 0x00083638
		public void FaceGetlist(HttpContext context)
		{
			try
			{
				string groupId = context.Request.Form["groupId"];
				string text = context.Request.Form["userId"];
				if (!string.IsNullOrWhiteSpace(text))
				{
					text = text.Replace("-", "_").ToLower();
				}
				string s = this.baidu_client.FaceGetlist(text, groupId, null).ToString();
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x000854E4 File Offset: 0x000836E4
		public void GroupGetusers(HttpContext context)
		{
			try
			{
				string groupId = context.Request.Form["groupId"];
				string value = context.Request.Form["start"];
				string value2 = context.Request.Form["length"];
				if (string.IsNullOrWhiteSpace(value))
				{
					value = "0";
				}
				if (string.IsNullOrWhiteSpace(value2))
				{
					value2 = "100";
				}
				Dictionary<string, object> options = new Dictionary<string, object>
				{
					{
						"start",
						value
					},
					{
						"length",
						value2
					}
				};
				string s = this.baidu_client.GroupGetusers(groupId, options).ToString();
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x000855D4 File Offset: 0x000837D4
		public void UserCopy(HttpContext context)
		{
			try
			{
				string text = context.Request.Form["userId"];
				if (!string.IsNullOrWhiteSpace(text))
				{
					text = text.Replace("-", "_").ToLower();
				}
				string value = context.Request.Form["src_group_id"];
				string value2 = context.Request.Form["dst_group_id"];
				Dictionary<string, object> options = new Dictionary<string, object>
				{
					{
						"src_group_id",
						value
					},
					{
						"dst_group_id",
						value2
					}
				};
				string s = this.baidu_client.UserCopy(text, options).ToString();
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x000856BC File Offset: 0x000838BC
		public void UserDelete(HttpContext context)
		{
			try
			{
				string groupId = context.Request.Form["groupId"];
				string text = context.Request.Form["userId"];
				if (!string.IsNullOrWhiteSpace(text))
				{
					text = text.Replace("-", "_").ToLower();
				}
				string s = this.baidu_client.UserDelete(groupId, text, null).ToString();
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00085768 File Offset: 0x00083968
		public void GroupAdd(HttpContext context)
		{
			try
			{
				string groupId = context.Request.Form["groupId"];
				string s = this.baidu_client.GroupAdd(groupId, null).ToString();
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x000857D8 File Offset: 0x000839D8
		public void GroupDelete(HttpContext context)
		{
			try
			{
				string groupId = context.Request.Form["groupId"];
				string s = this.baidu_client.GroupDelete(groupId, null).ToString();
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x00085848 File Offset: 0x00083A48
		public void GroupGetlist(HttpContext context)
		{
			try
			{
				string value = context.Request.Form["start"];
				string value2 = context.Request.Form["length"];
				if (string.IsNullOrWhiteSpace(value))
				{
					value = "0";
				}
				if (string.IsNullOrWhiteSpace(value2))
				{
					value2 = "100";
				}
				Dictionary<string, object> options = new Dictionary<string, object>
				{
					{
						"start",
						value
					},
					{
						"length",
						value2
					}
				};
				string s = this.baidu_client.GroupGetlist(options).ToString();
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00085920 File Offset: 0x00083B20
		public void PersonVerify(HttpContext context)
		{
			try
			{
				string imageType = "BASE64";
				string image = context.Request.Form["face"];
				string idCardNumber = context.Request.Form["idCardNumber"];
				string name = context.Request.Form["name"];
				string value = context.Request.Form["quality_control"];
				string value2 = context.Request.Form["liveness_control"];
				if (string.IsNullOrWhiteSpace(value))
				{
					value = "NORMAL";
				}
				if (string.IsNullOrWhiteSpace(value2))
				{
					value2 = "HIGH";
				}
				Dictionary<string, object> options = new Dictionary<string, object>
				{
					{
						"quality_control",
						value
					},
					{
						"liveness_control",
						value2
					}
				};
				string s = this.baidu_client.PersonVerify(image, imageType, idCardNumber, name, options).ToString();
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x00085A50 File Offset: 0x00083C50
		public void VideoSessioncode(HttpContext context)
		{
			try
			{
				string value = context.Request.Form["appid"];
				if (string.IsNullOrWhiteSpace(value))
				{
					value = "NORMAL";
				}
				Dictionary<string, object> options = new Dictionary<string, object>
				{
					{
						"appid",
						value
					}
				};
				string s = this.baidu_client.VideoSessioncode(options).ToString();
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00085AEC File Offset: 0x00083CEC
		public void FaceMatch(HttpContext context)
		{
			try
			{
				string value = "BASE64";
				string value2 = context.Request.Form["face1"];
				string value3 = context.Request.Form["face2"];
				string value4 = context.Request.Form["face_type"];
				string value5 = context.Request.Form["quality_control"];
				string value6 = context.Request.Form["liveness_control"];
				if (string.IsNullOrWhiteSpace(value4))
				{
					value4 = "LIVE";
				}
				if (string.IsNullOrWhiteSpace(value5))
				{
					value5 = "NONE";
				}
				if (string.IsNullOrWhiteSpace(value6))
				{
					value6 = "NONE";
				}
				JArray faces = new JArray
				{
					new JObject
					{
						{
							"image",
							value2
						},
						{
							"image_type",
							value
						},
						{
							"face_type",
							value4
						},
						{
							"quality_control",
							value5
						},
						{
							"liveness_control",
							value6
						}
					},
					new JObject
					{
						{
							"image",
							value3
						},
						{
							"image_type",
							value
						},
						{
							"face_type",
							value4
						},
						{
							"quality_control",
							value5
						},
						{
							"liveness_control",
							value6
						}
					}
				};
				string s = this.baidu_client.Match(faces).ToString();
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x00085D00 File Offset: 0x00083F00
		public void LiveFaceverify(HttpContext context)
		{
			try
			{
				string value = "BASE64";
				string value2 = context.Request.Form["face1"];
				string value3 = context.Request.Form["face2"];
				string value4 = context.Request.Form["face_field"];
				JArray faces = new JArray
				{
					new JObject
					{
						{
							"image",
							value2
						},
						{
							"image_type",
							value
						},
						{
							"face_field",
							value4
						}
					},
					new JObject
					{
						{
							"image",
							value3
						},
						{
							"image_type",
							value
						}
					}
				};
				string s = this.baidu_client.Faceverify(faces).ToString();
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00085E34 File Offset: 0x00084034
		public string ReadImg(string img)
		{
			return Convert.ToBase64String(File.ReadAllBytes(img));
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x00085E54 File Offset: 0x00084054
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040002D9 RID: 729
		private string APP_ID = "15556193";

		// Token: 0x040002DA RID: 730
		private string API_KEY = "mTWSE1nH2KSYdGEAR5x8xRyV";

		// Token: 0x040002DB RID: 731
		private string SECRET_KEY = "fF1ZgHla4dZ9Sg5swA4u6SA2h8ouhOMp";

		// Token: 0x040002DC RID: 732
		private Face baidu_client = null;
	}
}
