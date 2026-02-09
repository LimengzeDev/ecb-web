using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web;

// Token: 0x02000243 RID: 579
public class ListFileManager : Handler
{
	// Token: 0x060010FC RID: 4348 RVA: 0x00153968 File Offset: 0x00151B68
	public ListFileManager(HttpContext context, string pathToList, string[] searchExtensions) : base(context)
	{
		if (context.Session["path"] != null && context.Session["path"].ToString() != "")
		{
			this._path = context.Session["path"].ToString();
		}
		this.SearchExtensions = (from x in searchExtensions
		select x.ToLower()).ToArray<string>();
		this.PathToList = ((this._path == "") ? pathToList : this._path);
	}

	// Token: 0x060010FD RID: 4349 RVA: 0x00153A7C File Offset: 0x00151C7C
	public override void Process()
	{
		try
		{
			this.Start = (string.IsNullOrEmpty(base.Request["start"]) ? 0 : Convert.ToInt32(base.Request["start"]));
			this.Size = (string.IsNullOrEmpty(base.Request["size"]) ? Config.GetInt("imageManagerListSize") : Convert.ToInt32(base.Request["size"]));
		}
		catch (FormatException)
		{
			this.State = ListFileManager.ResultState.InvalidParam;
			this.WriteResult();
			return;
		}
		List<string> list = new List<string>();
		try
		{
			string localPath = base.Server.MapPath(this.PathToList);
			list.AddRange(from x in Directory.GetFiles(localPath, "*", SearchOption.AllDirectories)
			where this.SearchExtensions.Contains(Path.GetExtension(x).ToLower())
			select this.PathToList + x.Substring(localPath.Length).Replace("\\", "/"));
			this.Total = list.Count;
			this.FileList = (from x in list
			orderby x
			select x).Skip(this.Start).Take(this.Size).ToArray<string>();
		}
		catch (UnauthorizedAccessException)
		{
			this.State = ListFileManager.ResultState.AuthorizError;
		}
		catch (DirectoryNotFoundException)
		{
			this.State = ListFileManager.ResultState.PathNotFound;
		}
		catch (IOException)
		{
			this.State = ListFileManager.ResultState.IOError;
		}
		finally
		{
			this.WriteResult();
		}
	}

	// Token: 0x060010FE RID: 4350 RVA: 0x00153F9C File Offset: 0x0015219C
	private void WriteResult()
	{
		string stateString = this.GetStateString();
		var list;
		if (this.FileList != null)
		{
			list = from x in this.FileList
			select new
			{
				url = x,
				name = Regex.Match(x, "[^/]\\w+\\.\\w*", RegexOptions.IgnoreCase).ToString()
			};
		}
		else
		{
			list = null;
		}
		base.WriteJson(new
		{
			state = stateString,
			list = list,
			start = this.Start,
			size = this.Size,
			total = this.Total
		});
	}

	// Token: 0x060010FF RID: 4351 RVA: 0x00154000 File Offset: 0x00152200
	private string GetStateString()
	{
		switch (this.State)
		{
		case ListFileManager.ResultState.Success:
			return "SUCCESS";
		case ListFileManager.ResultState.InvalidParam:
			return "参数不正确";
		case ListFileManager.ResultState.AuthorizError:
			return "文件系统权限不足";
		case ListFileManager.ResultState.IOError:
			return "文件系统读取错误";
		case ListFileManager.ResultState.PathNotFound:
			return "路径不存在";
		default:
			return "未知错误";
		}
	}

	// Token: 0x0400204A RID: 8266
	private int Start;

	// Token: 0x0400204B RID: 8267
	private int Size;

	// Token: 0x0400204C RID: 8268
	private int Total;

	// Token: 0x0400204D RID: 8269
	private ListFileManager.ResultState State;

	// Token: 0x0400204E RID: 8270
	private string PathToList;

	// Token: 0x0400204F RID: 8271
	private string[] FileList;

	// Token: 0x04002050 RID: 8272
	private string[] SearchExtensions;

	// Token: 0x04002051 RID: 8273
	private string _path = "";

	// Token: 0x02000244 RID: 580
	private enum ResultState
	{
		// Token: 0x04002056 RID: 8278
		Success,
		// Token: 0x04002057 RID: 8279
		InvalidParam,
		// Token: 0x04002058 RID: 8280
		AuthorizError,
		// Token: 0x04002059 RID: 8281
		IOError,
		// Token: 0x0400205A RID: 8282
		PathNotFound
	}
}
