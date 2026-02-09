using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Text;
using WJDC.Model;
using YunEdu.DBUtility;

namespace WJDC.BLL
{
	// Token: 0x02000003 RID: 3
	public class WJDC_Options
	{
		// Token: 0x06000010 RID: 16 RVA: 0x00002CCC File Offset: 0x00000ECC
		public bool Exists(Guid Id)
		{
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			int num2;
			int num = DbHelperSQL.RunProcedure("UP_WJDC_Options_Exists", array, out num2, null);
			return num == 1;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002D30 File Offset: 0x00000F30
		public bool Add(WJDC_Options model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into WJDC_Options(");
			stringBuilder.Append("Id,SuerveryId,ItemId,OptionTitle,OptionImg,OptionFile,OptionFileName,SelectedNum,SortId,ColumnId,ColumnPath,TermId,SchoolYear)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@Id,@SuerveryId,@ItemId,@OptionTitle,@OptionImg,@OptionFile,@OptionFileName,@SelectedNum,@SortId,@ColumnId,@ColumnPath,@TermId,@SchoolYear)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OptionTitle", SqlDbType.NVarChar, 256),
				new SqlParameter("@OptionImg", SqlDbType.NVarChar, 255),
				new SqlParameter("@OptionFile", SqlDbType.NVarChar, 255),
				new SqlParameter("@OptionFileName", SqlDbType.NVarChar, 255),
				new SqlParameter("@SelectedNum", SqlDbType.Int, 4),
				new SqlParameter("@SortId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.SuerveryId;
			array[2].Value = model.ItemId;
			array[3].Value = model.OptionTitle;
			array[4].Value = model.OptionImg;
			array[5].Value = model.OptionFile;
			array[6].Value = model.OptionFileName;
			array[7].Value = model.SelectedNum;
			array[8].Value = model.SortId;
			array[9].Value = model.ColumnId;
			array[10].Value = model.ColumnPath;
			array[11].Value = model.TermId;
			array[12].Value = model.SchoolYear;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002F84 File Offset: 0x00001184
		public bool Update(WJDC_Options model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update WJDC_Options set ");
			stringBuilder.Append("SuerveryId=@SuerveryId,");
			stringBuilder.Append("ItemId=@ItemId,");
			stringBuilder.Append("OptionTitle=@OptionTitle,");
			stringBuilder.Append("OptionImg=@OptionImg,");
			stringBuilder.Append("OptionFile=@OptionFile,");
			stringBuilder.Append("OptionFileName=@OptionFileName,");
			stringBuilder.Append("SelectedNum=@SelectedNum,");
			stringBuilder.Append("SortId=@SortId,");
			stringBuilder.Append("ColumnId=@ColumnId,");
			stringBuilder.Append("ColumnPath=@ColumnPath,");
			stringBuilder.Append("TermId=@TermId,");
			stringBuilder.Append("SchoolYear=@SchoolYear");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@OptionTitle", SqlDbType.NVarChar, 256),
				new SqlParameter("@OptionImg", SqlDbType.NVarChar, 255),
				new SqlParameter("@OptionFile", SqlDbType.NVarChar, 255),
				new SqlParameter("@OptionFileName", SqlDbType.NVarChar, 255),
				new SqlParameter("@SelectedNum", SqlDbType.Int, 4),
				new SqlParameter("@SortId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnId", SqlDbType.Int, 4),
				new SqlParameter("@ColumnPath", SqlDbType.NVarChar, 100),
				new SqlParameter("@TermId", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@SchoolYear", SqlDbType.NVarChar, 10),
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.SuerveryId;
			array[1].Value = model.ItemId;
			array[2].Value = model.OptionTitle;
			array[3].Value = model.OptionImg;
			array[4].Value = model.OptionFile;
			array[5].Value = model.OptionFileName;
			array[6].Value = model.SelectedNum;
			array[7].Value = model.SortId;
			array[8].Value = model.ColumnId;
			array[9].Value = model.ColumnPath;
			array[10].Value = model.TermId;
			array[11].Value = model.SchoolYear;
			array[12].Value = model.Id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00003250 File Offset: 0x00001450
		public bool Delete(Guid Id, string rootPath)
		{
			DataTable dataTable = this.GetList("Id='" + Id + "'").Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (!string.IsNullOrEmpty(dataRow["OptionFile"].ToString()))
				{
					File.Delete(rootPath + dataRow["OptionFile"].ToString().Replace("/", "\\"));
				}
				if (!string.IsNullOrEmpty(dataRow["OptionImg"].ToString()))
				{
					File.Delete(rootPath + dataRow["OptionImg"].ToString().Replace("/", "\\"));
				}
			}
			int num = 0;
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			DbHelperSQL.RunProcedure("UP_WJDC_Options_Delete", array, out num, null);
			return num > 0;
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000033D0 File Offset: 0x000015D0
		public bool DeleteList(string Idlist, string rootPath)
		{
			DataTable dataTable = this.GetList("Id in(" + Idlist + ")").Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (!string.IsNullOrEmpty(dataRow["OptionFile"].ToString()))
				{
					File.Delete(rootPath + dataRow["OptionFile"].ToString().Replace("/", "\\"));
				}
				if (!string.IsNullOrEmpty(dataRow["OptionImg"].ToString()))
				{
					File.Delete(rootPath + dataRow["OptionImg"].ToString().Replace("/", "\\"));
				}
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from WJDC_Options ");
			stringBuilder.Append(" where Id in (" + Idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00003544 File Offset: 0x00001744
		public WJDC_Options GetModel(Guid Id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * from WJDC_Options ");
			stringBuilder.Append(" where Id=@Id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@Id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = Id;
			WJDC_Options wjdc_Options = new WJDC_Options();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			WJDC_Options result;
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

		// Token: 0x06000016 RID: 22 RVA: 0x000035FC File Offset: 0x000017FC
		public WJDC_Options DataRowToModel(DataRow row)
		{
			WJDC_Options wjdc_Options = new WJDC_Options();
			if (row != null)
			{
				if (row["Id"] != null && row["Id"].ToString() != "")
				{
					wjdc_Options.Id = new Guid(row["Id"].ToString());
				}
				if (row["SuerveryId"] != null && row["SuerveryId"].ToString() != "")
				{
					wjdc_Options.SuerveryId = new Guid(row["SuerveryId"].ToString());
				}
				if (row["ItemId"] != null && row["ItemId"].ToString() != "")
				{
					wjdc_Options.ItemId = new Guid(row["ItemId"].ToString());
				}
				if (row["OptionTitle"] != null)
				{
					wjdc_Options.OptionTitle = row["OptionTitle"].ToString();
				}
				if (row["OptionImg"] != null)
				{
					wjdc_Options.OptionImg = row["OptionImg"].ToString();
				}
				if (row["OptionFile"] != null)
				{
					wjdc_Options.OptionFile = row["OptionFile"].ToString();
				}
				if (row["OptionFileName"] != null)
				{
					wjdc_Options.OptionFileName = row["OptionFileName"].ToString();
				}
				if (row["SelectedNum"] != null && row["SelectedNum"].ToString() != "")
				{
					wjdc_Options.SelectedNum = new int?(int.Parse(row["SelectedNum"].ToString()));
				}
				if (row["SortId"] != null && row["SortId"].ToString() != "")
				{
					wjdc_Options.SortId = new int?(int.Parse(row["SortId"].ToString()));
				}
				if (row["ColumnId"] != null && row["ColumnId"].ToString() != "")
				{
					wjdc_Options.ColumnId = new int?(int.Parse(row["ColumnId"].ToString()));
				}
				if (row["ColumnPath"] != null)
				{
					wjdc_Options.ColumnPath = row["ColumnPath"].ToString();
				}
				if (row["TermId"] != null && row["TermId"].ToString() != "")
				{
					wjdc_Options.TermId = new Guid(row["TermId"].ToString());
				}
				if (row["SchoolYear"] != null)
				{
					wjdc_Options.SchoolYear = row["SchoolYear"].ToString();
				}
			}
			return wjdc_Options;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00003964 File Offset: 0x00001B64
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select * ");
			stringBuilder.Append(" FROM WJDC_Options ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000039CC File Offset: 0x00001BCC
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" * ");
			stringBuilder.Append(" FROM WJDC_Options ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00003A78 File Offset: 0x00001C78
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM WJDC_Options ");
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

		// Token: 0x0600001A RID: 26 RVA: 0x00003AEC File Offset: 0x00001CEC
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
			stringBuilder.Append(")AS Row, T.*  from WJDC_Options T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public bool DeleteByItemId(Guid ItemId, string rootPath)
		{
			DataTable dataTable = this.GetList("ItemId='" + ItemId + "'").Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (!string.IsNullOrEmpty(dataRow["OptionFile"].ToString()))
				{
					File.Delete(rootPath + dataRow["OptionFile"].ToString().Replace("/", "\\"));
				}
				if (!string.IsNullOrEmpty(dataRow["OptionImg"].ToString()))
				{
					File.Delete(rootPath + dataRow["OptionImg"].ToString().Replace("/", "\\"));
				}
			}
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@ItemId", SqlDbType.UniqueIdentifier)
			};
			array[0].Value = ItemId;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from WJDC_Options ");
			stringBuilder.Append(" where ItemId=@ItemId  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00003D4C File Offset: 0x00001F4C
		public int GetSelectedNum(Guid OptionsId)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select SelectedNum FROM WJDC_Options where id='" + OptionsId + "'");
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

		// Token: 0x0600001D RID: 29 RVA: 0x00003DA4 File Offset: 0x00001FA4
		public bool DeleteBySuerveryId(Guid SuerveryId, string rootPath)
		{
			DataTable dataTable = this.GetList("SuerveryId='" + SuerveryId + "'").Tables[0];
			foreach (object obj in dataTable.Rows)
			{
				DataRow dataRow = (DataRow)obj;
				if (!string.IsNullOrEmpty(dataRow["OptionFile"].ToString()))
				{
					File.Delete(rootPath + dataRow["OptionFile"].ToString().Replace("/", "\\"));
				}
				if (!string.IsNullOrEmpty(dataRow["OptionImg"].ToString()))
				{
					File.Delete(rootPath + dataRow["OptionImg"].ToString().Replace("/", "\\"));
				}
			}
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@SuerveryId", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = SuerveryId;
			int num = DbHelperSQL.ExecuteSql("DELETE WJDC_Options WHERE SuerveryId=@SuerveryId", array, null);
			return num > 0;
		}
	}
}
