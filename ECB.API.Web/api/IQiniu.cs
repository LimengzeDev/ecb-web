using System;
using System.Collections.Generic;
using System.Web;
using NUnit.Framework;
using Qiniu.Http;
using Qiniu.Storage;
using Qiniu.Util;

namespace ECB.API.Web.api
{
	// Token: 0x0200008D RID: 141
	public class IQiniu : IHttpHandler
	{
		// Token: 0x06000577 RID: 1399 RVA: 0x00087A14 File Offset: 0x00085C14
		public void ProcessRequest(HttpContext context)
		{
			context.Response.ContentType = "application/json";
			string text = context.Request.QueryString["action"];
			if (!string.IsNullOrWhiteSpace(text))
			{
				string text2 = text;
				switch (text2)
				{
				case "GetUploadToken":
					this.GetUploadToken(context);
					break;
				case "GetDownloadPrivateToken":
					this.GetDownloadPrivateToken(context);
					break;
				case "GetDownloadPublicToken":
					this.GetDownloadPublicToken(context);
					break;
				case "GetListFiles":
					this.GetListFiles(context);
					break;
				case "GetFileInfo":
					this.GetFileInfo(context);
					break;
				case "DeleteFile":
					this.DeleteFile(context);
					break;
				case "DeleteFileAfterDays":
					this.DeleteFileAfterDays(context);
					break;
				case "CopyFile":
					this.CopyFile(context);
					break;
				case "MoveFile":
					this.MoveFile(context);
					break;
				case "ChangeMime":
					this.ChangeMime(context);
					break;
				case "ChangeType":
					this.ChangeType(context);
					break;
				case "FetchFile":
					this.FetchFile(context);
					break;
				case "Prefetch":
					this.Prefetch(context);
					break;
				case "BatchGetFileInfo":
					this.BatchGetFileInfo(context);
					break;
				case "BatchChangeType":
					this.BatchChangeType(context);
					break;
				case "BatchDeleteFile":
					this.BatchDeleteFile(context);
					break;
				case "BatchCopyFile":
					this.BatchCopyFile(context);
					break;
				case "BatchMoveFile":
					this.BatchMoveFile(context);
					break;
				case "BatchDeleteFileAfterDays":
					this.BatchDeleteFileAfterDays(context);
					break;
				}
			}
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00087CA8 File Offset: 0x00085EA8
		public void UploadFile(HttpContext context)
		{
			try
			{
				Random random = new Random();
				string text = string.Format("UploadFileTest_{0}.dat", random.Next());
				string text2 = "";
				Mac mac = new Mac(this._AK, this._SK);
				PutPolicy putPolicy = new PutPolicy();
				putPolicy.Scope = this._Bucket + ":" + text;
				putPolicy.SetExpires(3600);
				string text3 = Auth.CreateUploadToken(mac, putPolicy.ToJsonString());
				FormUploader formUploader = new FormUploader(new Config
				{
					Zone = Zone.ZONE_CN_South,
					UseHttps = false,
					UseCdnDomains = true,
					ChunkSize = 4
				});
				HttpResult httpResult = formUploader.UploadFile(text2, text, text3, null);
				Assert.AreEqual(200, httpResult.Code);
				context.Response.Write(httpResult.ToString());
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00087DC8 File Offset: 0x00085FC8
		public void UploadBigFile(HttpContext context)
		{
			try
			{
				Random random = new Random();
				string text = string.Format("UploadFileTest_{0}.dat", random.Next());
				string text2 = "";
				Mac mac = new Mac(this._AK, this._SK);
				PutPolicy putPolicy = new PutPolicy();
				putPolicy.Scope = this._Bucket + ":" + text;
				putPolicy.SetExpires(3600);
				string text3 = Auth.CreateUploadToken(mac, putPolicy.ToJsonString());
				ResumableUploader resumableUploader = new ResumableUploader(new Config
				{
					Zone = Zone.ZONE_CN_South,
					UseHttps = false,
					UseCdnDomains = true,
					ChunkSize = 32
				});
				HttpResult httpResult = resumableUploader.UploadFile(text2, text, text3, null);
				Assert.AreEqual(200, httpResult.Code);
				context.Response.Write(httpResult.ToString());
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message);
			}
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00087EE8 File Offset: 0x000860E8
		public void GetUploadToken(HttpContext context)
		{
			try
			{
				Mac mac = new Mac(this._AK, this._SK);
				string text = context.Request.QueryString["key"];
				PutPolicy putPolicy = new PutPolicy();
				if (string.IsNullOrWhiteSpace(text))
				{
					putPolicy.Scope = this._Bucket;
				}
				else
				{
					putPolicy.Scope = this._Bucket + ":" + text;
				}
				putPolicy.SetExpires(3600);
				string s = Auth.CreateUploadToken(mac, putPolicy.ToJsonString());
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message.Replace("\r\n", ""));
			}
		}

		// Token: 0x0600057B RID: 1403 RVA: 0x00087FC0 File Offset: 0x000861C0
		public void GetDownloadPrivateToken(HttpContext context)
		{
			try
			{
				Mac mac = new Mac(this._AK, this._SK);
				string text = context.Request.QueryString["key"];
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new Exception("key参数不能为空");
				}
				string s = DownloadManager.CreatePrivateUrl(mac, this._domain, text, 3600);
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message.Replace("\r\n", ""));
			}
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0008806C File Offset: 0x0008626C
		public void GetDownloadPublicToken(HttpContext context)
		{
			try
			{
				string text = context.Request.QueryString["key"];
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new Exception("key参数不能为空");
				}
				string s = DownloadManager.CreatePublishUrl(this._domain, text);
				context.Response.Write(s);
			}
			catch (Exception ex)
			{
				context.Response.Write(ex.Message.Replace("\r\n", ""));
			}
		}

		// Token: 0x0600057D RID: 1405 RVA: 0x00088100 File Offset: 0x00086300
		public void GetListFiles(HttpContext context)
		{
			ResultInfo resultInfo = new ResultInfo("200", "成功");
			try
			{
				string text = context.Request.QueryString["marker"];
				string text2 = context.Request.QueryString["prefix"];
				string text3 = context.Request.QueryString["delimiter"];
				string text4 = context.Request.QueryString["limit"];
				if (string.IsNullOrWhiteSpace(text4))
				{
					text4 = "100";
				}
				Mac mac = new Mac(this._AK, this._SK);
				BucketManager bucketManager = new BucketManager(mac, new Config
				{
					Zone = Zone.ZONE_CN_South
				});
				ListResult listResult = bucketManager.ListFiles(this._Bucket, text2, text, int.Parse(text4), text3);
				resultInfo.code = listResult.Code.ToString();
				resultInfo.msg = listResult.Text;
			}
			catch (Exception ex)
			{
				resultInfo.code = "-1";
				resultInfo.msg = string.Format("{{\"error\":\"{0}\"}}", ex.Message.Replace("\r\n", ""));
			}
			finally
			{
				if (string.IsNullOrWhiteSpace(resultInfo.msg))
				{
					resultInfo.msg = "\"\"";
				}
				context.Response.Write(string.Format("{{\"code\":{0},\"msg\":{1}}}", resultInfo.code, resultInfo.msg));
			}
		}

		// Token: 0x0600057E RID: 1406 RVA: 0x000882B8 File Offset: 0x000864B8
		public void GetFileInfo(HttpContext context)
		{
			ResultInfo resultInfo = new ResultInfo("200", "成功");
			try
			{
				string text = context.Request.QueryString["key"];
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new Exception("key参数不能为空");
				}
				Mac mac = new Mac(this._AK, this._SK);
				BucketManager bucketManager = new BucketManager(mac, new Config
				{
					Zone = Zone.ZONE_CN_South
				});
				HttpResult httpResult = bucketManager.Stat(this._Bucket, text);
				resultInfo.code = httpResult.Code.ToString();
				resultInfo.msg = httpResult.Text;
			}
			catch (Exception ex)
			{
				resultInfo.code = "-1";
				resultInfo.msg = string.Format("{{\"error\":\"{0}\"}}", ex.Message.Replace("\r\n", ""));
			}
			finally
			{
				if (string.IsNullOrWhiteSpace(resultInfo.msg))
				{
					resultInfo.msg = "\"\"";
				}
				context.Response.Write(string.Format("{{\"code\":{0},\"msg\":{1}}}", resultInfo.code, resultInfo.msg));
			}
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x0008840C File Offset: 0x0008660C
		public void DeleteFile(HttpContext context)
		{
			ResultInfo resultInfo = new ResultInfo("200", "成功");
			try
			{
				string text = context.Request.QueryString["key"];
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new Exception("key参数不能为空");
				}
				Mac mac = new Mac(this._AK, this._SK);
				BucketManager bucketManager = new BucketManager(mac, new Config
				{
					Zone = Zone.ZONE_CN_South
				});
				HttpResult httpResult = bucketManager.Delete(this._Bucket, text);
				resultInfo.code = httpResult.Code.ToString();
				resultInfo.msg = httpResult.Text;
			}
			catch (Exception ex)
			{
				resultInfo.code = "-1";
				resultInfo.msg = string.Format("{{\"error\":\"{0}\"}}", ex.Message.Replace("\r\n", ""));
			}
			finally
			{
				if (string.IsNullOrWhiteSpace(resultInfo.msg))
				{
					resultInfo.msg = "\"\"";
				}
				context.Response.Write(string.Format("{{\"code\":{0},\"msg\":{1}}}", resultInfo.code, resultInfo.msg));
			}
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x00088560 File Offset: 0x00086760
		public void DeleteFileAfterDays(HttpContext context)
		{
			ResultInfo resultInfo = new ResultInfo("200", "成功");
			try
			{
				string text = context.Request.QueryString["key"];
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new Exception("key参数不能为空");
				}
				string text2 = context.Request.QueryString["days"];
				if (string.IsNullOrWhiteSpace(text2))
				{
					text2 = "0";
				}
				Mac mac = new Mac(this._AK, this._SK);
				BucketManager bucketManager = new BucketManager(mac, new Config
				{
					Zone = Zone.ZONE_CN_South
				});
				HttpResult httpResult = bucketManager.DeleteAfterDays(this._Bucket, text, int.Parse(text2));
				resultInfo.code = httpResult.Code.ToString();
				resultInfo.msg = httpResult.Text;
			}
			catch (Exception ex)
			{
				resultInfo.code = "-1";
				resultInfo.msg = string.Format("{{\"error\":\"{0}\"}}", ex.Message.Replace("\r\n", ""));
			}
			finally
			{
				if (string.IsNullOrWhiteSpace(resultInfo.msg))
				{
					resultInfo.msg = "\"\"";
				}
				context.Response.Write(string.Format("{{\"code\":{0},\"msg\":{1}}}", resultInfo.code, resultInfo.msg));
			}
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x00088700 File Offset: 0x00086900
		public void CopyFile(HttpContext context)
		{
			ResultInfo resultInfo = new ResultInfo("200", "成功");
			try
			{
				string text = context.Request.QueryString["key"];
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new Exception("key参数不能为空");
				}
				string text2 = context.Request.QueryString["dstKey"];
				if (string.IsNullOrWhiteSpace(text2))
				{
					text2 = text + "-copy";
				}
				string text3 = context.Request.QueryString["dstBucket"];
				if (string.IsNullOrWhiteSpace(text3))
				{
					text3 = this._Bucket;
				}
				Mac mac = new Mac(this._AK, this._SK);
				BucketManager bucketManager = new BucketManager(mac, new Config
				{
					Zone = Zone.ZONE_CN_South
				});
				HttpResult httpResult = bucketManager.Copy(this._Bucket, text, text3, text2, true);
				resultInfo.code = httpResult.Code.ToString();
				resultInfo.msg = httpResult.Text;
			}
			catch (Exception ex)
			{
				resultInfo.code = "-1";
				resultInfo.msg = string.Format("{{\"error\":\"{0}\"}}", ex.Message.Replace("\r\n", ""));
			}
			finally
			{
				if (string.IsNullOrWhiteSpace(resultInfo.msg))
				{
					resultInfo.msg = "\"\"";
				}
				context.Response.Write(string.Format("{{\"code\":{0},\"msg\":{1}}}", resultInfo.code, resultInfo.msg));
			}
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x000888D4 File Offset: 0x00086AD4
		public void MoveFile(HttpContext context)
		{
			ResultInfo resultInfo = new ResultInfo("200", "成功");
			try
			{
				string text = context.Request.QueryString["key"];
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new Exception("key参数不能为空");
				}
				string text2 = context.Request.QueryString["dstkey"];
				if (string.IsNullOrWhiteSpace(text2))
				{
					text2 = text + "-move";
				}
				string text3 = context.Request.QueryString["dstBucket"];
				if (string.IsNullOrWhiteSpace(text3))
				{
					text3 = this._Bucket;
				}
				Mac mac = new Mac(this._AK, this._SK);
				BucketManager bucketManager = new BucketManager(mac, new Config
				{
					Zone = Zone.ZONE_CN_South
				});
				HttpResult httpResult = bucketManager.Move(this._Bucket, text, text3, text2, true);
				resultInfo.code = httpResult.Code.ToString();
				resultInfo.msg = httpResult.Text;
			}
			catch (Exception ex)
			{
				resultInfo.code = "-1";
				resultInfo.msg = string.Format("{{\"error\":\"{0}\"}}", ex.Message.Replace("\r\n", ""));
			}
			finally
			{
				if (string.IsNullOrWhiteSpace(resultInfo.msg))
				{
					resultInfo.msg = "\"\"";
				}
				context.Response.Write(string.Format("{{\"code\":{0},\"msg\":{1}}}", resultInfo.code, resultInfo.msg));
			}
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x00088AA8 File Offset: 0x00086CA8
		public void ChangeMime(HttpContext context)
		{
			ResultInfo resultInfo = new ResultInfo("200", "成功");
			try
			{
				string text = context.Request.QueryString["key"];
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new Exception("key参数不能为空");
				}
				string text2 = context.Request.QueryString["mime"];
				if (string.IsNullOrWhiteSpace(text2))
				{
					throw new Exception("mime参数不能为空");
				}
				Mac mac = new Mac(this._AK, this._SK);
				BucketManager bucketManager = new BucketManager(mac, new Config
				{
					Zone = Zone.ZONE_CN_South
				});
				HttpResult httpResult = bucketManager.ChangeMime(this._Bucket, text, text2);
				resultInfo.code = httpResult.Code.ToString();
				resultInfo.msg = httpResult.Text;
			}
			catch (Exception ex)
			{
				resultInfo.code = "-1";
				resultInfo.msg = string.Format("{{\"error\":\"{0}\"}}", ex.Message.Replace("\r\n", ""));
			}
			finally
			{
				if (string.IsNullOrWhiteSpace(resultInfo.msg))
				{
					resultInfo.msg = "\"\"";
				}
				context.Response.Write(string.Format("{{\"code\":{0},\"msg\":{1}}}", resultInfo.code, resultInfo.msg));
			}
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00088C48 File Offset: 0x00086E48
		public void ChangeType(HttpContext context)
		{
			ResultInfo resultInfo = new ResultInfo("200", "成功");
			try
			{
				string text = context.Request.QueryString["key"];
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new Exception("key参数不能为空");
				}
				string text2 = context.Request.QueryString["newType"];
				if (string.IsNullOrWhiteSpace(text2))
				{
					throw new Exception("newType参数不能为空");
				}
				Mac mac = new Mac(this._AK, this._SK);
				BucketManager bucketManager = new BucketManager(mac, new Config
				{
					Zone = Zone.ZONE_CN_South
				});
				HttpResult httpResult = bucketManager.ChangeType(this._Bucket, text, int.Parse(text2));
				resultInfo.code = httpResult.Code.ToString();
				resultInfo.msg = httpResult.Text;
			}
			catch (Exception ex)
			{
				resultInfo.code = "-1";
				resultInfo.msg = string.Format("{{\"error\":\"{0}\"}}", ex.Message.Replace("\r\n", ""));
			}
			finally
			{
				if (string.IsNullOrWhiteSpace(resultInfo.msg))
				{
					resultInfo.msg = "\"\"";
				}
				context.Response.Write(string.Format("{{\"code\":{0},\"msg\":{1}}}", resultInfo.code, resultInfo.msg));
			}
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x00088DEC File Offset: 0x00086FEC
		public void FetchFile(HttpContext context)
		{
			ResultInfo resultInfo = new ResultInfo("200", "成功");
			try
			{
				string text = context.Request.QueryString["resUrl"];
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new Exception("resUrl参数不能为空");
				}
				string text2 = context.Request.QueryString["key"];
				if (string.IsNullOrWhiteSpace(text2))
				{
					throw new Exception("key参数不能为空");
				}
				Mac mac = new Mac(this._AK, this._SK);
				BucketManager bucketManager = new BucketManager(mac, new Config
				{
					Zone = Zone.ZONE_CN_South
				});
				HttpResult httpResult = bucketManager.Fetch(text, this._Bucket, text2);
				resultInfo.code = httpResult.Code.ToString();
				resultInfo.msg = httpResult.Text;
			}
			catch (Exception ex)
			{
				resultInfo.code = "-1";
				resultInfo.msg = string.Format("{{\"error\":\"{0}\"}}", ex.Message.Replace("\r\n", ""));
			}
			finally
			{
				if (string.IsNullOrWhiteSpace(resultInfo.msg))
				{
					resultInfo.msg = "\"\"";
				}
				context.Response.Write(string.Format("{{\"code\":{0},\"msg\":{1}}}", resultInfo.code, resultInfo.msg));
			}
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x00088F8C File Offset: 0x0008718C
		public void Prefetch(HttpContext context)
		{
			ResultInfo resultInfo = new ResultInfo("200", "成功");
			try
			{
				string text = context.Request.QueryString["key"];
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new Exception("key参数不能为空");
				}
				Mac mac = new Mac(this._AK, this._SK);
				BucketManager bucketManager = new BucketManager(mac, new Config
				{
					Zone = Zone.ZONE_CN_South
				});
				HttpResult httpResult = bucketManager.Prefetch(this._Bucket, text);
				resultInfo.code = httpResult.Code.ToString();
				resultInfo.msg = httpResult.Text;
			}
			catch (Exception ex)
			{
				resultInfo.code = "-1";
				resultInfo.msg = string.Format("{{\"error\":\"{0}\"}}", ex.Message.Replace("\r\n", ""));
			}
			finally
			{
				if (string.IsNullOrWhiteSpace(resultInfo.msg))
				{
					resultInfo.msg = "\"\"";
				}
				context.Response.Write(string.Format("{{\"code\":{0},\"msg\":{1}}}", resultInfo.code, resultInfo.msg));
			}
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x000890E0 File Offset: 0x000872E0
		public void BatchGetFileInfo(HttpContext context)
		{
			ResultInfo resultInfo = new ResultInfo("200", "成功");
			try
			{
				string[] array = null;
				if (!string.IsNullOrWhiteSpace(context.Request.QueryString["keys"]))
				{
					array = context.Request.QueryString["keys"].Split(new char[]
					{
						'|'
					});
				}
				if (array == null)
				{
					throw new Exception("keys参数不能为空");
				}
				Mac mac = new Mac(this._AK, this._SK);
				BucketManager bucketManager = new BucketManager(mac, new Config
				{
					Zone = Zone.ZONE_CN_South
				});
				List<string> list = new List<string>();
				foreach (string text in array)
				{
					if (!string.IsNullOrWhiteSpace(text))
					{
						string item = bucketManager.StatOp(this._Bucket, text);
						list.Add(item);
					}
				}
				BatchResult batchResult = bucketManager.Batch(list);
				resultInfo.code = batchResult.Code.ToString();
				resultInfo.msg = batchResult.Text;
			}
			catch (Exception ex)
			{
				resultInfo.code = "-1";
				resultInfo.msg = string.Format("{{\"error\":\"{0}\"}}", ex.Message.Replace("\r\n", ""));
			}
			finally
			{
				if (string.IsNullOrWhiteSpace(resultInfo.msg))
				{
					resultInfo.msg = "\"\"";
				}
				context.Response.Write(string.Format("{{\"code\":{0},\"msg\":{1}}}", resultInfo.code, resultInfo.msg));
			}
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x000892D4 File Offset: 0x000874D4
		public void BatchChangeType(HttpContext context)
		{
			ResultInfo resultInfo = new ResultInfo("200", "成功");
			try
			{
				string[] array = null;
				if (!string.IsNullOrWhiteSpace(context.Request.QueryString["keys"]))
				{
					array = context.Request.QueryString["keys"].Split(new char[]
					{
						'|'
					});
				}
				if (array == null)
				{
					throw new Exception("keys参数不能为空");
				}
				string text = context.Request.QueryString["newType"];
				if (string.IsNullOrWhiteSpace(text))
				{
					text = "0";
				}
				Mac mac = new Mac(this._AK, this._SK);
				BucketManager bucketManager = new BucketManager(mac, new Config
				{
					Zone = Zone.ZONE_CN_South
				});
				List<string> list = new List<string>();
				foreach (string text2 in array)
				{
					if (!string.IsNullOrWhiteSpace(text2))
					{
						string item = bucketManager.ChangeTypeOp(this._Bucket, text2, int.Parse(text));
						list.Add(item);
					}
				}
				BatchResult batchResult = bucketManager.Batch(list);
				resultInfo.code = batchResult.Code.ToString();
				resultInfo.msg = batchResult.Text;
			}
			catch (Exception ex)
			{
				resultInfo.code = "-1";
				resultInfo.msg = string.Format("{{\"error\":\"{0}\"}}", ex.Message.Replace("\r\n", ""));
			}
			finally
			{
				if (string.IsNullOrWhiteSpace(resultInfo.msg))
				{
					resultInfo.msg = "\"\"";
				}
				context.Response.Write(string.Format("{{\"code\":{0},\"msg\":{1}}}", resultInfo.code, resultInfo.msg));
			}
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x000894FC File Offset: 0x000876FC
		public void BatchDeleteFile(HttpContext context)
		{
			ResultInfo resultInfo = new ResultInfo("200", "成功");
			try
			{
				string[] array = null;
				if (!string.IsNullOrWhiteSpace(context.Request.QueryString["keys"]))
				{
					array = context.Request.QueryString["keys"].Split(new char[]
					{
						'|'
					});
				}
				if (array == null)
				{
					throw new Exception("keys参数不能为空");
				}
				Mac mac = new Mac(this._AK, this._SK);
				BucketManager bucketManager = new BucketManager(mac, new Config
				{
					Zone = Zone.ZONE_CN_South
				});
				List<string> list = new List<string>();
				foreach (string text in array)
				{
					if (!string.IsNullOrWhiteSpace(text))
					{
						string item = bucketManager.DeleteOp(this._Bucket, text);
						list.Add(item);
					}
				}
				BatchResult batchResult = bucketManager.Batch(list);
				resultInfo.code = batchResult.Code.ToString();
				resultInfo.msg = batchResult.Text;
			}
			catch (Exception ex)
			{
				resultInfo.code = "-1";
				resultInfo.msg = string.Format("{{\"error\":\"{0}\"}}", ex.Message.Replace("\r\n", ""));
			}
			finally
			{
				if (string.IsNullOrWhiteSpace(resultInfo.msg))
				{
					resultInfo.msg = "\"\"";
				}
				context.Response.Write(string.Format("{{\"code\":{0},\"msg\":{1}}}", resultInfo.code, resultInfo.msg));
			}
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x000896F0 File Offset: 0x000878F0
		public void BatchCopyFile(HttpContext context)
		{
			ResultInfo resultInfo = new ResultInfo("200", "成功");
			try
			{
				string text = context.Request.QueryString["dstBucket"];
				if (string.IsNullOrWhiteSpace(text))
				{
					throw new Exception("dstBucket参数不能为空");
				}
				string[] array = null;
				if (!string.IsNullOrWhiteSpace(context.Request.QueryString["keys"]))
				{
					array = context.Request.QueryString["keys"].Split(new char[]
					{
						'|'
					});
				}
				if (array == null)
				{
					throw new Exception("keys参数不能为空");
				}
				Mac mac = new Mac(this._AK, this._SK);
				BucketManager bucketManager = new BucketManager(mac, new Config
				{
					Zone = Zone.ZONE_CN_South
				});
				List<string> list = new List<string>();
				foreach (string text2 in array)
				{
					if (!string.IsNullOrWhiteSpace(text2))
					{
						string item = bucketManager.CopyOp(this._Bucket, text2, text, text2, true);
						list.Add(item);
					}
				}
				BatchResult batchResult = bucketManager.Batch(list);
				resultInfo.code = batchResult.Code.ToString();
				resultInfo.msg = batchResult.Text;
			}
			catch (Exception ex)
			{
				resultInfo.code = "-1";
				resultInfo.msg = string.Format("{{\"error\":\"{0}\"}}", ex.Message.Replace("\r\n", ""));
			}
			finally
			{
				if (string.IsNullOrWhiteSpace(resultInfo.msg))
				{
					resultInfo.msg = "\"\"";
				}
				context.Response.Write(string.Format("{{\"code\":{0},\"msg\":{1}}}", resultInfo.code, resultInfo.msg));
			}
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x0008991C File Offset: 0x00087B1C
		public void BatchMoveFile(HttpContext context)
		{
			ResultInfo resultInfo = new ResultInfo("200", "成功");
			try
			{
				string[] array = null;
				if (!string.IsNullOrWhiteSpace(context.Request.QueryString["keys"]))
				{
					array = context.Request.QueryString["keys"].Split(new char[]
					{
						'|'
					});
				}
				if (array == null)
				{
					throw new Exception("keys参数不能为空");
				}
				string text = context.Request.QueryString["dstBucket"];
				if (string.IsNullOrWhiteSpace(text))
				{
					text = this._Bucket;
				}
				Mac mac = new Mac(this._AK, this._SK);
				BucketManager bucketManager = new BucketManager(mac, new Config
				{
					Zone = Zone.ZONE_CN_South
				});
				List<string> list = new List<string>();
				foreach (string text2 in array)
				{
					if (!string.IsNullOrWhiteSpace(text2))
					{
						string item = bucketManager.MoveOp(this._Bucket, text2, text, text2 + "-batch-move", true);
						list.Add(item);
					}
				}
				BatchResult batchResult = bucketManager.Batch(list);
				resultInfo.code = batchResult.Code.ToString();
				resultInfo.msg = batchResult.Text;
			}
			catch (Exception ex)
			{
				resultInfo.code = "-1";
				resultInfo.msg = string.Format("{{\"error\":\"{0}\"}}", ex.Message.Replace("\r\n", ""));
			}
			finally
			{
				if (string.IsNullOrWhiteSpace(resultInfo.msg))
				{
					resultInfo.msg = "\"\"";
				}
				context.Response.Write(string.Format("{{\"code\":{0},\"msg\":{1}}}", resultInfo.code, resultInfo.msg));
			}
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x00089B50 File Offset: 0x00087D50
		public void BatchDeleteFileAfterDays(HttpContext context)
		{
			ResultInfo resultInfo = new ResultInfo("200", "成功");
			try
			{
				string[] array = null;
				if (!string.IsNullOrWhiteSpace(context.Request.QueryString["keys"]))
				{
					array = context.Request.QueryString["keys"].Split(new char[]
					{
						'|'
					});
				}
				if (array == null)
				{
					throw new Exception("keys参数不能为空");
				}
				string text = context.Request.QueryString["days"];
				if (string.IsNullOrWhiteSpace(text))
				{
					text = "0";
				}
				Mac mac = new Mac(this._AK, this._SK);
				BucketManager bucketManager = new BucketManager(mac, new Config
				{
					Zone = Zone.ZONE_CN_South
				});
				List<string> list = new List<string>();
				foreach (string text2 in array)
				{
					if (!string.IsNullOrWhiteSpace(text2))
					{
						string item = bucketManager.DeleteAfterDaysOp(this._Bucket, text2, int.Parse(text));
						list.Add(item);
					}
				}
				BatchResult batchResult = bucketManager.Batch(list);
				resultInfo.code = batchResult.Code.ToString();
				resultInfo.msg = batchResult.Text;
			}
			catch (Exception ex)
			{
				resultInfo.code = "-1";
				resultInfo.msg = string.Format("{{\"error\":\"{0}\"}}", ex.Message.Replace("\r\n", ""));
			}
			finally
			{
				if (string.IsNullOrWhiteSpace(resultInfo.msg))
				{
					resultInfo.msg = "\"\"";
				}
				context.Response.Write(string.Format("{{\"code\":{0},\"msg\":{1}}}", resultInfo.code, resultInfo.msg));
			}
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x00089D7C File Offset: 0x00087F7C
		public bool VerifyUser(HttpContext context)
		{
			bool flag = false;
			bool result;
			try
			{
				if (string.IsNullOrWhiteSpace(context.Request.Form["UserName"]) || string.IsNullOrWhiteSpace(context.Request.Form["Pwd"]))
				{
					throw new Exception("用户名和密码不能为空！");
				}
				string text = context.Request.Form["UserName"];
				string text2 = context.Request.Form["Pwd"];
				result = flag;
			}
			catch (Exception ex)
			{
				context.Response.Write(string.Format("{{\"code\":\"{0}\",\"msg\":\"{1}\"}}", "0", ex.Message));
				result = flag;
			}
			return result;
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x00089E58 File Offset: 0x00088058
		public bool IsReusable
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040002E1 RID: 737
		private string _AK = "Rk1KLsJt36ujRK86avAiH3bUv_zZOyWREnR4L4Wi";

		// Token: 0x040002E2 RID: 738
		private string _SK = "F672emUqwnO7_6W1ShD52T_2UhPjIb6cY6I8aufq";

		// Token: 0x040002E3 RID: 739
		private string _Bucket = "xueyun";

		// Token: 0x040002E4 RID: 740
		private string _domain = "http://res2.jxncxy.com";
	}
}
