using AlshUP.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace AlshUP;

public static class Core
{
    public static UPClothesContext Context = new UPClothesContext(
        new Microsoft.EntityFrameworkCore.DbContextOptionsBuilder<UPClothesContext>().UseSqlServer("Data Source=ARTEMIY;Initial Catalog=UPClothes;Integrated Security=True;Trust Server Certificate=True").Options);
}
