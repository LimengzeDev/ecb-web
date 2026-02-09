using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using ClassBrand.Model;
using YunEdu.DBUtility;

namespace ClassBrand.BLL
{
	// Token: 0x0200000C RID: 12
	public class ecb_news
	{
		// Token: 0x06000067 RID: 103 RVA: 0x00006AA8 File Offset: 0x00004CA8
		public bool Exists(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from ecb_news");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00006B10 File Offset: 0x00004D10
		public bool Add(ecb_news model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into ecb_news(");
			stringBuilder.Append("Id,ColumnId,ColumnPath,CategoryId,ImgUrl,Title,ZhaiYao,Content,Author,AddTime,UpdateUser,UpdateTime,Sort,IsPublish,IsTop,IsSlide)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@ColumnId,@ColumnPath,@CategoryId,@ImgUrl,@Title,@ZhaiYao,@Content,@Author,@AddTime,@UpdateUser,@UpdateTime,@Sort,@IsPublish,@IsTop,@IsSlide)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CategoryId", SqlDbType.Int, 4),
				new SqlParameter("@ImgUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@Title", SqlDbType.NVarChar, 255),
				new SqlParameter("@ZhaiYao", SqlDbType.NVarChar, 255),
				new SqlParameter("@Content", SqlDbType.NVarChar, -1),
				new SqlParameter("@Author", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AddTime", SqlDbType.DateTime),
				new SqlParameter("@UpdateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@Sort", SqlDbType.Int, 4),
				new SqlParameter("@IsPublish", SqlDbType.Int, 4),
				new SqlParameter("@IsTop", SqlDbType.Int, 4),
				new SqlParameter("@IsSlide", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.ColumnId;
			array[2].Value = model.ColumnPath;
			array[3].Value = model.CategoryId;
			array[4].Value = model.ImgUrl;
			array[5].Value = model.Title;
			array[6].Value = model.ZhaiYao;
			array[7].Value = model.Content;
			array[8].Value = model.Author;
			array[9].Value = model.AddTime;
			array[10].Value = model.UpdateUser;
			array[11].Value = model.UpdateTime;
			array[12].Value = model.Sort;
			array[13].Value = model.IsPublish;
			array[14].Value = model.IsTop;
			array[15].Value = model.IsSlide;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00006DD4 File Offset: 0x00004FD4
		public bool Update(ecb_news model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update ecb_news set ");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("CategoryId=@CategoryId,");
			stringBuilder.Append("ImgUrl=@ImgUrl,");
			stringBuilder.Append("Title=@Title,");
			stringBuilder.Append("ZhaiYao=@ZhaiYao,");
			stringBuilder.Append("Content=@Content,");
			stringBuilder.Append("Author=@Author,");
			stringBuilder.Append("AddTime=@AddTime,");
			stringBuilder.Append("UpdateUser=@UpdateUser,");
			stringBuilder.Append("UpdateTime=@UpdateTime,");
			stringBuilder.Append("Sort=@Sort,");
			stringBuilder.Append("IsPublish=@IsPublish,");
			stringBuilder.Append("IsTop=@IsTop,");
			stringBuilder.Append("IsSlide=@IsSlide");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 500),
				new SqlParameter("@CategoryId", SqlDbType.Int, 4),
				new SqlParameter("@ImgUrl", SqlDbType.NVarChar, 255),
				new SqlParameter("@Title", SqlDbType.NVarChar, 255),
				new SqlParameter("@ZhaiYao", SqlDbType.NVarChar, 255),
				new SqlParameter("@Content", SqlDbType.NVarChar, -1),
				new SqlParameter("@Author", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@AddTime", SqlDbType.DateTime),
				new SqlParameter("@UpdateUser", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@UpdateTime", SqlDbType.DateTime),
				new SqlParameter("@Sort", SqlDbType.Int, 4),
				new SqlParameter("@IsPublish", SqlDbType.Int, 4),
				new SqlParameter("@IsTop", SqlDbType.Int, 4),
				new SqlParameter("@IsSlide", SqlDbType.Int, 4),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.ColumnId;
			array[1].Value = model.ColumnPath;
			array[2].Value = model.CategoryId;
			array[3].Value = model.ImgUrl;
			array[4].Value = model.Title;
			array[5].Value = model.ZhaiYao;
			array[6].Value = model.Content;
			array[7].Value = model.Author;
			array[8].Value = model.AddTime;
			array[9].Value = model.UpdateUser;
			array[10].Value = model.UpdateTime;
			array[11].Value = model.Sort;
			array[12].Value = model.IsPublish;
			array[13].Value = model.IsTop;
			array[14].Value = model.IsSlide;
			array[15].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00007134 File Offset: 0x00005334
		public bool Delete(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_news ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000071B4 File Offset: 0x000053B4
		public bool DeleteList(string Idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from ecb_news ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00007210 File Offset: 0x00005410
		public ecb_news GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 Id,ColumnId,ColumnPath,CategoryId,ImgUrl,Title,ZhaiYao,Content,Author,AddTime,UpdateUser,UpdateTime,Sort,IsPublish,IsTop,IsSlide from ecb_news ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			ecb_news ecb_news = new ecb_news();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			ecb_news result;
			if (dataSet.Tables[0].Rows.Count > 0)
			{
				result = this.DataRowToModel(dataSet.Tables[0].Rows[0]);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x000072C8 File Offset: 0x000054C8
		public ecb_news DataRowToModel(DataRow row)
		{
			ecb_news ecb_news = new ecb_news();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					ecb_news.Id = new Guid(row["Id"].ToString());
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					ecb_news.ColumnId = int.Parse(row["ColumnId"].ToString());
				}
				if (row["ColumnPath"] != null)
				{
					ecb_news.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["CategoryId"] != null && row["CategoryId"].ToString() != "")
				{
					ecb_news.CategoryId = int.Parse(row["CategoryId"].ToString());
				}
				if (row["ImgUrl"] != null)
				{
					ecb_news.ImgUrl = row["ImgUrl"].ToString();
				}
				if (row["Title"] != null)
				{
					ecb_news.Title = row["Title"].ToString();
				}
				if (row["ZhaiYao"] != null)
				{
					ecb_news.ZhaiYao = row["ZhaiYao"].ToString();
				}
				if (row["Content"] != null)
				{
					ecb_news.Content = row["Content"].ToString();
				}
				if (row["Author"] != null && row["Author"].ToString() != "")
				{
					ecb_news.Author = new Guid(row["Author"].ToString());
				}
				if (row["AddTime"] != null && row["AddTime"].ToString() != "")
				{
					ecb_news.AddTime = DateTime.Parse(row["AddTime"].ToString());
				}
				if (row["UpdateUser"] != null && row["UpdateUser"].ToString() != "")
				{
					ecb_news.UpdateUser = new Guid(row["UpdateUser"].ToString());
				}
				if (row["UpdateTime"] != null && row["UpdateTime"].ToString() != "")
				{
					ecb_news.UpdateTime = new DateTime?(DateTime.Parse(row["UpdateTime"].ToString()));
				}
				if (row["Sort"] != null && row["Sort"].ToString() != "")
				{
					ecb_news.Sort = int.Parse(row["Sort"].ToString());
				}
				if (row["IsPublish"] != null && row["IsPublish"].ToString() != "")
				{
					ecb_news.IsPublish = int.Parse(row["IsPublish"].ToString());
				}
				if (row["IsTop"] != null && row["IsTop"].ToString() != "")
				{
					ecb_news.IsTop = int.Parse(row["IsTop"].ToString());
				}
				if (row["IsSlide"] != null && row["IsSlide"].ToString() != "")
				{
					ecb_news.IsSlide = int.Parse(row["IsSlide"].ToString());
				}
			}
			return ecb_news;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000773C File Offset: 0x0000593C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select Id,ColumnId,ColumnPath,CategoryId,ImgUrl,Title,ZhaiYao,Content,Author,AddTime,UpdateUser,UpdateTime,Sort,IsPublish,IsTop,IsSlide ");
			stringBuilder.Append(" FROM ecb_news ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x000077A4 File Offset: 0x000059A4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" Id,ColumnId,ColumnPath,CategoryId,ImgUrl,Title,ZhaiYao,Content,Author,AddTime,UpdateUser,UpdateTime,Sort,IsPublish,IsTop,IsSlide ");
			stringBuilder.Append(" FROM ecb_news ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00007850 File Offset: 0x00005A50
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM ecb_news ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			object single = DbHelperSQL.GetSingle(stringBuilder.ToString(), null);
			int result;
			if (single == null)
			{
				result = 0;
			}
			else
			{
				result = Convert.ToInt32(single);
			}
			return result;
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000078C4 File Offset: 0x00005AC4
		public DataSet GetListByPage(string strWhere, string orderby, int startIndex, int endIndex)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SELECT * FROM ( ");
			stringBuilder.Append(" SELECT ROW_NUMBER() OVER (");
			if (!string.IsNullOrEmpty(orderby.Trim()))
			{
				stringBuilder.Append("order by T." + orderby);
			}
			else
			{
				stringBuilder.Append("order by T.Id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from ecb_news T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
