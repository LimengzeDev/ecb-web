using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using XSBD.Model;
using YunEdu.DBUtility;

namespace XSBD.BLL
{
	// Token: 0x02000009 RID: 9
	public class GK_ExamScore
	{
		// Token: 0x06000063 RID: 99 RVA: 0x00007F3C File Offset: 0x0000613C
		public bool Exists(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) from GK_ExamScore");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			return DbHelperSQL.Exists(stringBuilder.ToString(), array, null);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00007FA4 File Offset: 0x000061A4
		public bool Add(GK_ExamScore model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("insert into GK_ExamScore(");
			stringBuilder.Append("id,年份,编号,班级,考试类别,序号,姓名,学校学生类型,报考类别,考生号无前缀,身份证尾号,语文,数学,外语,综合,技术,本科总分,专科总分,本科排名,专科排名,学校,考生号有前缀,准考证号,排名备注,录取备注,录取状态,计划性质名称,录取专业,录取批次,录取科类,录取时间,院校代号,录取院校,flag)");
			stringBuilder.Append(" values (");
			stringBuilder.Append("@id,@年份,@编号,@班级,@考试类别,@序号,@姓名,@学校学生类型,@报考类别,@考生号无前缀,@身份证尾号,@语文,@数学,@外语,@综合,@技术,@本科总分,@专科总分,@本科排名,@专科排名,@学校,@考生号有前缀,@准考证号,@排名备注,@录取备注,@录取状态,@计划性质名称,@录取专业,@录取批次,@录取科类,@录取时间,@院校代号,@录取院校,@flag)");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16),
				new SqlParameter("@年份", SqlDbType.NVarChar, 50),
				new SqlParameter("@编号", SqlDbType.Int, 4),
				new SqlParameter("@班级", SqlDbType.Int, 4),
				new SqlParameter("@考试类别", SqlDbType.NVarChar, 50),
				new SqlParameter("@序号", SqlDbType.Int, 4),
				new SqlParameter("@姓名", SqlDbType.NVarChar, 50),
				new SqlParameter("@学校学生类型", SqlDbType.NVarChar, 50),
				new SqlParameter("@报考类别", SqlDbType.NVarChar, 50),
				new SqlParameter("@考生号无前缀", SqlDbType.NVarChar, 50),
				new SqlParameter("@身份证尾号", SqlDbType.NVarChar, 50),
				new SqlParameter("@语文", SqlDbType.Decimal, 9),
				new SqlParameter("@数学", SqlDbType.Decimal, 9),
				new SqlParameter("@外语", SqlDbType.Decimal, 9),
				new SqlParameter("@综合", SqlDbType.Decimal, 9),
				new SqlParameter("@技术", SqlDbType.Decimal, 9),
				new SqlParameter("@本科总分", SqlDbType.Decimal, 9),
				new SqlParameter("@专科总分", SqlDbType.Decimal, 9),
				new SqlParameter("@本科排名", SqlDbType.Int, 4),
				new SqlParameter("@专科排名", SqlDbType.Int, 4),
				new SqlParameter("@学校", SqlDbType.NVarChar, 50),
				new SqlParameter("@考生号有前缀", SqlDbType.NVarChar, 50),
				new SqlParameter("@准考证号", SqlDbType.NVarChar, 50),
				new SqlParameter("@排名备注", SqlDbType.NVarChar, -1),
				new SqlParameter("@录取备注", SqlDbType.NVarChar, -1),
				new SqlParameter("@录取状态", SqlDbType.NVarChar, 50),
				new SqlParameter("@计划性质名称", SqlDbType.NVarChar, 50),
				new SqlParameter("@录取专业", SqlDbType.NVarChar, 50),
				new SqlParameter("@录取批次", SqlDbType.NVarChar, 50),
				new SqlParameter("@录取科类", SqlDbType.NVarChar, 50),
				new SqlParameter("@录取时间", SqlDbType.Date, 3),
				new SqlParameter("@院校代号", SqlDbType.NVarChar, 50),
				new SqlParameter("@录取院校", SqlDbType.NVarChar, 50),
				new SqlParameter("@flag", SqlDbType.Int, 4)
			};
			array[0].Value = Guid.NewGuid();
			array[1].Value = model.年份;
			array[2].Value = model.编号;
			array[3].Value = model.班级;
			array[4].Value = model.考试类别;
			array[5].Value = model.序号;
			array[6].Value = model.姓名;
			array[7].Value = model.学校学生类型;
			array[8].Value = model.报考类别;
			array[9].Value = model.考生号无前缀;
			array[10].Value = model.身份证尾号;
			array[11].Value = model.语文;
			array[12].Value = model.数学;
			array[13].Value = model.外语;
			array[14].Value = model.综合;
			array[15].Value = model.技术;
			array[16].Value = model.本科总分;
			array[17].Value = model.专科总分;
			array[18].Value = model.本科排名;
			array[19].Value = model.专科排名;
			array[20].Value = model.学校;
			array[21].Value = model.考生号有前缀;
			array[22].Value = model.准考证号;
			array[23].Value = model.排名备注;
			array[24].Value = model.录取备注;
			array[25].Value = model.录取状态;
			array[26].Value = model.计划性质名称;
			array[27].Value = model.录取专业;
			array[28].Value = model.录取批次;
			array[29].Value = model.录取科类;
			array[30].Value = model.录取时间;
			array[31].Value = model.院校代号;
			array[32].Value = model.录取院校;
			array[33].Value = model.flag;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000084E4 File Offset: 0x000066E4
		public bool Update(GK_ExamScore model)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("update GK_ExamScore set ");
			stringBuilder.Append("年份=@年份,");
			stringBuilder.Append("编号=@编号,");
			stringBuilder.Append("班级=@班级,");
			stringBuilder.Append("考试类别=@考试类别,");
			stringBuilder.Append("序号=@序号,");
			stringBuilder.Append("姓名=@姓名,");
			stringBuilder.Append("学校学生类型=@学校学生类型,");
			stringBuilder.Append("报考类别=@报考类别,");
			stringBuilder.Append("考生号无前缀=@考生号无前缀,");
			stringBuilder.Append("身份证尾号=@身份证尾号,");
			stringBuilder.Append("语文=@语文,");
			stringBuilder.Append("数学=@数学,");
			stringBuilder.Append("外语=@外语,");
			stringBuilder.Append("综合=@综合,");
			stringBuilder.Append("技术=@技术,");
			stringBuilder.Append("本科总分=@本科总分,");
			stringBuilder.Append("专科总分=@专科总分,");
			stringBuilder.Append("本科排名=@本科排名,");
			stringBuilder.Append("专科排名=@专科排名,");
			stringBuilder.Append("学校=@学校,");
			stringBuilder.Append("考生号有前缀=@考生号有前缀,");
			stringBuilder.Append("准考证号=@准考证号,");
			stringBuilder.Append("排名备注=@排名备注,");
			stringBuilder.Append("录取备注=@录取备注,");
			stringBuilder.Append("录取状态=@录取状态,");
			stringBuilder.Append("计划性质名称=@计划性质名称,");
			stringBuilder.Append("录取专业=@录取专业,");
			stringBuilder.Append("录取批次=@录取批次,");
			stringBuilder.Append("录取科类=@录取科类,");
			stringBuilder.Append("录取时间=@录取时间,");
			stringBuilder.Append("院校代号=@院校代号,");
			stringBuilder.Append("录取院校=@录取院校,");
			stringBuilder.Append("flag=@flag");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@年份", SqlDbType.NVarChar, 50),
				new SqlParameter("@编号", SqlDbType.Int, 4),
				new SqlParameter("@班级", SqlDbType.Int, 4),
				new SqlParameter("@考试类别", SqlDbType.NVarChar, 50),
				new SqlParameter("@序号", SqlDbType.Int, 4),
				new SqlParameter("@姓名", SqlDbType.NVarChar, 50),
				new SqlParameter("@学校学生类型", SqlDbType.NVarChar, 50),
				new SqlParameter("@报考类别", SqlDbType.NVarChar, 50),
				new SqlParameter("@考生号无前缀", SqlDbType.NVarChar, 50),
				new SqlParameter("@身份证尾号", SqlDbType.NVarChar, 50),
				new SqlParameter("@语文", SqlDbType.Decimal, 9),
				new SqlParameter("@数学", SqlDbType.Decimal, 9),
				new SqlParameter("@外语", SqlDbType.Decimal, 9),
				new SqlParameter("@综合", SqlDbType.Decimal, 9),
				new SqlParameter("@技术", SqlDbType.Decimal, 9),
				new SqlParameter("@本科总分", SqlDbType.Decimal, 9),
				new SqlParameter("@专科总分", SqlDbType.Decimal, 9),
				new SqlParameter("@本科排名", SqlDbType.Int, 4),
				new SqlParameter("@专科排名", SqlDbType.Int, 4),
				new SqlParameter("@学校", SqlDbType.NVarChar, 50),
				new SqlParameter("@考生号有前缀", SqlDbType.NVarChar, 50),
				new SqlParameter("@准考证号", SqlDbType.NVarChar, 50),
				new SqlParameter("@排名备注", SqlDbType.NVarChar, -1),
				new SqlParameter("@录取备注", SqlDbType.NVarChar, -1),
				new SqlParameter("@录取状态", SqlDbType.NVarChar, 50),
				new SqlParameter("@计划性质名称", SqlDbType.NVarChar, 50),
				new SqlParameter("@录取专业", SqlDbType.NVarChar, 50),
				new SqlParameter("@录取批次", SqlDbType.NVarChar, 50),
				new SqlParameter("@录取科类", SqlDbType.NVarChar, 50),
				new SqlParameter("@录取时间", SqlDbType.Date, 3),
				new SqlParameter("@院校代号", SqlDbType.NVarChar, 50),
				new SqlParameter("@录取院校", SqlDbType.NVarChar, 50),
				new SqlParameter("@flag", SqlDbType.Int, 4),
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = model.年份;
			array[1].Value = model.编号;
			array[2].Value = model.班级;
			array[3].Value = model.考试类别;
			array[4].Value = model.序号;
			array[5].Value = model.姓名;
			array[6].Value = model.学校学生类型;
			array[7].Value = model.报考类别;
			array[8].Value = model.考生号无前缀;
			array[9].Value = model.身份证尾号;
			array[10].Value = model.语文;
			array[11].Value = model.数学;
			array[12].Value = model.外语;
			array[13].Value = model.综合;
			array[14].Value = model.技术;
			array[15].Value = model.本科总分;
			array[16].Value = model.专科总分;
			array[17].Value = model.本科排名;
			array[18].Value = model.专科排名;
			array[19].Value = model.学校;
			array[20].Value = model.考生号有前缀;
			array[21].Value = model.准考证号;
			array[22].Value = model.排名备注;
			array[23].Value = model.录取备注;
			array[24].Value = model.录取状态;
			array[25].Value = model.计划性质名称;
			array[26].Value = model.录取专业;
			array[27].Value = model.录取批次;
			array[28].Value = model.录取科类;
			array[29].Value = model.录取时间;
			array[30].Value = model.院校代号;
			array[31].Value = model.录取院校;
			array[32].Value = model.flag;
			array[33].Value = model.id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00008B98 File Offset: 0x00006D98
		public bool Delete(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from GK_ExamScore ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), array, null);
			return num > 0;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00008C18 File Offset: 0x00006E18
		public bool DeleteList(string idlist)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("delete from GK_ExamScore ");
			stringBuilder.Append(" where id in (" + idlist + ")  ");
			int num = DbHelperSQL.ExecuteSql(stringBuilder.ToString(), null);
			return num > 0;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00008C74 File Offset: 0x00006E74
		public GK_ExamScore GetModel(Guid id)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select  top 1 id,年份,编号,班级,考试类别,序号,姓名,学校学生类型,报考类别,考生号无前缀,身份证尾号,语文,数学,外语,综合,技术,本科总分,专科总分,本科排名,专科排名,学校,考生号有前缀,准考证号,排名备注,录取备注,录取状态,计划性质名称,录取专业,录取批次,录取科类,录取时间,院校代号,录取院校,flag from GK_ExamScore ");
			stringBuilder.Append(" where id=@id ");
			SqlParameter[] array = new SqlParameter[]
			{
				new SqlParameter("@id", SqlDbType.UniqueIdentifier, 16)
			};
			array[0].Value = id;
			GK_ExamScore gk_ExamScore = new GK_ExamScore();
			DataSet dataSet = DbHelperSQL.Query(stringBuilder.ToString(), array, null);
			GK_ExamScore result;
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

		// Token: 0x06000069 RID: 105 RVA: 0x00008D2C File Offset: 0x00006F2C
		public GK_ExamScore DataRowToModel(DataRow row)
		{
			GK_ExamScore gk_ExamScore = new GK_ExamScore();
			if (row != null)
			{
				if (row["id"] != null && row["id"].ToString() != "")
				{
					gk_ExamScore.id = new Guid(row["id"].ToString());
				}
				if (row["年份"] != null)
				{
					gk_ExamScore.年份 = row["年份"].ToString();
				}
				if (row["编号"] != null && row["编号"].ToString() != "")
				{
					gk_ExamScore.编号 = new int?(int.Parse(row["编号"].ToString()));
				}
				if (row["班级"] != null && row["班级"].ToString() != "")
				{
					gk_ExamScore.班级 = new int?(int.Parse(row["班级"].ToString()));
				}
				if (row["考试类别"] != null)
				{
					gk_ExamScore.考试类别 = row["考试类别"].ToString();
				}
				if (row["序号"] != null && row["序号"].ToString() != "")
				{
					gk_ExamScore.序号 = new int?(int.Parse(row["序号"].ToString()));
				}
				if (row["姓名"] != null)
				{
					gk_ExamScore.姓名 = row["姓名"].ToString();
				}
				if (row["学校学生类型"] != null)
				{
					gk_ExamScore.学校学生类型 = row["学校学生类型"].ToString();
				}
				if (row["报考类别"] != null)
				{
					gk_ExamScore.报考类别 = row["报考类别"].ToString();
				}
				if (row["考生号无前缀"] != null)
				{
					gk_ExamScore.考生号无前缀 = row["考生号无前缀"].ToString();
				}
				if (row["身份证尾号"] != null)
				{
					gk_ExamScore.身份证尾号 = row["身份证尾号"].ToString();
				}
				if (row["语文"] != null && row["语文"].ToString() != "")
				{
					gk_ExamScore.语文 = new decimal?(decimal.Parse(row["语文"].ToString()));
				}
				if (row["数学"] != null && row["数学"].ToString() != "")
				{
					gk_ExamScore.数学 = new decimal?(decimal.Parse(row["数学"].ToString()));
				}
				if (row["外语"] != null && row["外语"].ToString() != "")
				{
					gk_ExamScore.外语 = new decimal?(decimal.Parse(row["外语"].ToString()));
				}
				if (row["综合"] != null && row["综合"].ToString() != "")
				{
					gk_ExamScore.综合 = new decimal?(decimal.Parse(row["综合"].ToString()));
				}
				if (row["技术"] != null && row["技术"].ToString() != "")
				{
					gk_ExamScore.技术 = new decimal?(decimal.Parse(row["技术"].ToString()));
				}
				if (row["本科总分"] != null && row["本科总分"].ToString() != "")
				{
					gk_ExamScore.本科总分 = new decimal?(decimal.Parse(row["本科总分"].ToString()));
				}
				if (row["专科总分"] != null && row["专科总分"].ToString() != "")
				{
					gk_ExamScore.专科总分 = new decimal?(decimal.Parse(row["专科总分"].ToString()));
				}
				if (row["本科排名"] != null && row["本科排名"].ToString() != "")
				{
					gk_ExamScore.本科排名 = new int?(int.Parse(row["本科排名"].ToString()));
				}
				if (row["专科排名"] != null && row["专科排名"].ToString() != "")
				{
					gk_ExamScore.专科排名 = new int?(int.Parse(row["专科排名"].ToString()));
				}
				if (row["学校"] != null)
				{
					gk_ExamScore.学校 = row["学校"].ToString();
				}
				if (row["考生号有前缀"] != null)
				{
					gk_ExamScore.考生号有前缀 = row["考生号有前缀"].ToString();
				}
				if (row["准考证号"] != null)
				{
					gk_ExamScore.准考证号 = row["准考证号"].ToString();
				}
				if (row["排名备注"] != null)
				{
					gk_ExamScore.排名备注 = row["排名备注"].ToString();
				}
				if (row["录取备注"] != null)
				{
					gk_ExamScore.录取备注 = row["录取备注"].ToString();
				}
				if (row["录取状态"] != null)
				{
					gk_ExamScore.录取状态 = row["录取状态"].ToString();
				}
				if (row["计划性质名称"] != null)
				{
					gk_ExamScore.计划性质名称 = row["计划性质名称"].ToString();
				}
				if (row["录取专业"] != null)
				{
					gk_ExamScore.录取专业 = row["录取专业"].ToString();
				}
				if (row["录取批次"] != null)
				{
					gk_ExamScore.录取批次 = row["录取批次"].ToString();
				}
				if (row["录取科类"] != null)
				{
					gk_ExamScore.录取科类 = row["录取科类"].ToString();
				}
				if (row["录取时间"] != null && row["录取时间"].ToString() != "")
				{
					gk_ExamScore.录取时间 = new DateTime?(DateTime.Parse(row["录取时间"].ToString()));
				}
				if (row["院校代号"] != null)
				{
					gk_ExamScore.院校代号 = row["院校代号"].ToString();
				}
				if (row["录取院校"] != null)
				{
					gk_ExamScore.录取院校 = row["录取院校"].ToString();
				}
				if (row["flag"] != null && row["flag"].ToString() != "")
				{
					gk_ExamScore.flag = new int?(int.Parse(row["flag"].ToString()));
				}
			}
			return gk_ExamScore;
		}

		// Token: 0x0600006A RID: 106 RVA: 0x0000957C File Offset: 0x0000777C
		public DataSet GetList(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select id,年份,编号,班级,考试类别,序号,姓名,学校学生类型,报考类别,考生号无前缀,身份证尾号,语文,数学,外语,综合,技术,本科总分,专科总分,本科排名,专科排名,学校,考生号有前缀,准考证号,排名备注,录取备注,录取状态,计划性质名称,录取专业,录取批次,录取科类,录取时间,院校代号,录取院校,flag ");
			stringBuilder.Append(" FROM GK_ExamScore ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000095E4 File Offset: 0x000077E4
		public DataSet GetList(int Top, string strWhere, string filedOrder)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select ");
			if (Top > 0)
			{
				stringBuilder.Append(" top " + Top.ToString());
			}
			stringBuilder.Append(" id,年份,编号,班级,考试类别,序号,姓名,学校学生类型,报考类别,考生号无前缀,身份证尾号,语文,数学,外语,综合,技术,本科总分,专科总分,本科排名,专科排名,学校,考生号有前缀,准考证号,排名备注,录取备注,录取状态,计划性质名称,录取专业,录取批次,录取科类,录取时间,院校代号,录取院校,flag ");
			stringBuilder.Append(" FROM GK_ExamScore ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" order by " + filedOrder);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00009690 File Offset: 0x00007890
		public int GetRecordCount(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select count(1) FROM GK_ExamScore ");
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

		// Token: 0x0600006D RID: 109 RVA: 0x00009704 File Offset: 0x00007904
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
				stringBuilder.Append("order by T.id desc");
			}
			stringBuilder.Append(")AS Row, T.*  from GK_ExamScore T ");
			if (!string.IsNullOrEmpty(strWhere.Trim()))
			{
				stringBuilder.Append(" WHERE " + strWhere);
			}
			stringBuilder.Append(" ) TT");
			stringBuilder.AppendFormat(" WHERE TT.Row between {0} and {1}", startIndex, endIndex);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x000097C8 File Offset: 0x000079C8
		public DataSet ExeclOut(string strWhere)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select 班级,语文,数学,外语,综合,技术,本科总分,专科总分,录取院校 ");
			stringBuilder.Append(" FROM GK_ExamScore ");
			if (strWhere.Trim() != "")
			{
				stringBuilder.Append(" where " + strWhere);
			}
			stringBuilder.Append(" Order By 序号 ");
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x0000983C File Offset: 0x00007A3C
		public DataSet BindSelete(string file, string Order)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("select DISTINCT(" + file + ")   ");
			stringBuilder.Append(" FROM GK_ExamScore ");
			stringBuilder.Append(" WHERE " + file + " IS NOT  NULL");
			stringBuilder.Append(" Order by " + Order);
			return DbHelperSQL.Query(stringBuilder.ToString(), null);
		}
	}
}
