using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _231103014_Bugra_Berkay_Seneloglu.DAL;

public partial class Ziyaretci
{
	[Key]
	public int Id { get; set; }


    public string? Ziyaretciadsoyad { get; set; }

    public string? Ziyaretcimail { get; set; }

    public string? Ziyaretcisehir { get; set; }

    public string? Ziyaretcimesaj { get; set; }

}
