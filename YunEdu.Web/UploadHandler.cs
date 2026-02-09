using System;
using System.IO;
using System.Linq;
using System.Web;

// Token: 0x02000247 RID: 583
public class UploadHandler : Handler
{
	// Token: 0x1700011F RID: 287
	// (get) Token: 0x06001108 RID: 4360 RVA: 0x001542A4 File Offset: 0x001524A4
	// (set) Token: 0x06001109 RID: 4361 RVA: 0x001542AC File Offset: 0x001524AC
	public UploadConfig UploadConfig { get; private set; }

	// Token: 0x17000120 RID: 288
	// (get) Token: 0x0600110A RID: 4362 RVA: 0x001542B5 File Offset: 0x001524B5
	// (set) Token: 0x0600110B RID: 4363 RVA: 0x001542BD File Offset: 0x001524BD
	public UploadResult Result { get; private set; }

	// Token: 0x0600110C RID: 4364 RVA: 0x001542C8 File Offset: 0x001524C8
	public UploadHandler(HttpContext context, UploadConfig config) : base(context)
	{
		if (context.Session["path"] != null && context.Session["path"].ToString() != "")
		{
			this._path = context.Session["path"].ToString() + "{filename}";
		}
		this.UploadConfig = config;
		this.Result = new UploadResult
		{
			State = UploadState.Unknown
		};
	}

	// Token: 0x0600110D RID: 4365 RVA: 0x0015435C File Offset: 0x0015255C
	public override void Process()
	{
		byte[] array = null;
		string text = null;
		if (this.UploadConfig.Base64)
		{
			text = this.UploadConfig.Base64Filename;
			array = Convert.FromBase64String(base.Request[this.UploadConfig.UploadFieldName]);
		}
		else
		{
			HttpPostedFile httpPostedFile = base.Request.Files[this.UploadConfig.UploadFieldName];
			text = httpPostedFile.FileName;
			if (!this.CheckFileType(text))
			{
				this.Result.State = UploadState.TypeNotAllow;
				this.WriteResult();
				return;
			}
			if (!this.CheckFileSize(httpPostedFile.ContentLength))
			{
				this.Result.State = UploadState.SizeLimitExceed;
				this.WriteResult();
				return;
			}
			array = new byte[httpPostedFile.ContentLength];
			try
			{
				httpPostedFile.InputStream.Read(array, 0, httpPostedFile.ContentLength);
			}
			catch (Exception)
			{
				this.Result.State = UploadState.NetworkError;
				this.WriteResult();
			}
		}
		this.Result.OriginFileName = text;
		string text2 = (this._path == "") ? PathFormatter.Format(text, this.UploadConfig.PathFormat) : PathFormatter.Format(text, this._path);
		string path = base.Server.MapPath(text2);
		if (File.Exists(path))
		{
			text = DateTime.Now.ToString("yyyyMMddHHmmssfff") + new Random().Next(111, 999) + text.Substring(text.LastIndexOf('.'));
			text2 = ((this._path == "") ? PathFormatter.Format(text, this.UploadConfig.PathFormat) : PathFormatter.Format(text, this._path));
			path = base.Server.MapPath(text2);
		}
		try
		{
			if (!Directory.Exists(Path.GetDirectoryName(path)))
			{
				Directory.CreateDirectory(Path.GetDirectoryName(path));
			}
			File.WriteAllBytes(path, array);
			this.Result.Url = text2;
			this.Result.State = UploadState.Success;
		}
		catch (Exception ex)
		{
			this.Result.State = UploadState.FileAccessError;
			this.Result.ErrorMessage = ex.Message;
		}
		finally
		{
			this.WriteResult();
		}
	}

	// Token: 0x0600110E RID: 4366 RVA: 0x001547DC File Offset: 0x001529DC
	private void WriteResult()
	{
		base.WriteJson(new
		{
			state = this.GetStateMessage(this.Result.State),
			url = this.Result.Url,
			title = this.Result.OriginFileName,
			original = this.Result.OriginFileName,
			error = this.Result.ErrorMessage
		});
	}

	// Token: 0x0600110F RID: 4367 RVA: 0x00154834 File Offset: 0x00152A34
	private string GetStateMessage(UploadState state)
	{
		switch (state)
		{
		case UploadState.NetworkError:
			return "网络错误";
		case UploadState.FileAccessError:
			return "文件访问出错，请检查写入权限";
		case UploadState.TypeNotAllow:
			return "不允许的文件格式";
		case UploadState.SizeLimitExceed:
			return "文件大小超出服务器限制";
		case UploadState.Success:
			return "SUCCESS";
		default:
			return "未知错误";
		}
	}

	// Token: 0x06001110 RID: 4368 RVA: 0x00154890 File Offset: 0x00152A90
	private bool CheckFileType(string filename)
	{
		string value = Path.GetExtension(filename).ToLower();
		return (from x in this.UploadConfig.AllowExtensions
		select x.ToLower()).Contains(value);
	}

	// Token: 0x06001111 RID: 4369 RVA: 0x001548DC File Offset: 0x00152ADC
	private bool CheckFileSize(int size)
	{
		return size < this.UploadConfig.SizeLimit;
	}

	// Token: 0x0400205C RID: 8284
	private string _path = "";
}
