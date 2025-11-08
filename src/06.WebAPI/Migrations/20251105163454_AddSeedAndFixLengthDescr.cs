using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MyApp.WebAPI.Migrations
{
    /// <inheritdoc />
    public partial class AddSeedAndFixLengthDescr : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Courses",
                type: "nvarchar(max)",
                maxLength: 255,
                nullable: false,
                comment: "Detailed Course Description",
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200,
                oldComment: "Detailed Course Description");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Categories",
                type: "nvarchar(max)",
                maxLength: 255,
                nullable: false,
                comment: "Detailed Category Description",
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500,
                oldComment: "Detailed Category Description");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                column: "Description",
                value: "Asian merupakan kategori makanan yang mencakup cita rasa dari berbagai negara di Asia seperti Indonesia, Jepang, Korea, Thailand, dan China. Setiap hidangan memiliki karakteristik unik yang sering kali memadukan rasa manis, asin, pedas, dan gurih. Makanan Asia juga dikenal karena penggunaan rempah-rempah alami, saus fermentasi, serta bahan segar seperti sayuran, daging, dan seafood. Beberapa contoh populer meliputi sushi, ramen, rendang, pad thai, dan dim sum. Sajian ini sering diolah dengan teknik khas seperti menggoreng cepat, mengukus, atau memanggang di atas bara api untuk menjaga aroma dan rasa autentik.");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                column: "Description",
                value: "Cold Drink merupakan kategori kursus yang berfokus pada minuman dingin menyegarkan seperti jus, smoothies, milkshake, mocktail, dan minuman berbasis kopi atau teh es. Peserta akan mempelajari teknik pencampuran, penggunaan bahan alami, serta cara penyajian yang menarik untuk meningkatkan daya tarik visual dan rasa. Kelas ini juga mengajarkan dasar-dasar pembuatan sirup homemade, infused water, dan tips menjaga rasa minuman tetap stabil dalam penyimpanan. Cocok bagi pemula atau pelaku bisnis minuman yang ingin mengembangkan resep inovatif dengan bahan lokal maupun internasional.");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                column: "Description",
                value: "Cookies merupakan kategori kursus yang berfokus pada teknik pembuatan kue kering modern dan tradisional. Peserta akan belajar memahami jenis tepung, mentega, serta cara menciptakan tekstur yang renyah di luar namun lembut di dalam. Dalam kursus ini, Anda juga akan diajarkan cara menggunakan bahan tambahan seperti cokelat, kacang, buah kering, dan rempah untuk memperkaya rasa. Setiap sesi dirancang agar mudah diikuti, baik untuk kebutuhan rumahan maupun produksi skala kecil. Kursus ini membantu Anda menguasai resep cookies yang menarik dan layak jual.");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                column: "Description",
                value: "Dessert merupakan kategori yang menghadirkan berbagai resep penutup manis dari seluruh dunia. Peserta akan belajar membuat puding, mousse, tart, dan berbagai kreasi plating modern yang menggugah selera. Kursus ini menekankan keseimbangan rasa dan estetika penyajian. Anda akan memahami teknik pembuatan dasar seperti custard, karamel, hingga penggunaan bahan premium seperti cokelat couverture dan vanilla bean. Kelas ini cocok untuk siapa saja yang ingin mengembangkan kreativitas di bidang pastry atau menambah menu andalan di bisnis kuliner modern.");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                column: "Description",
                value: "Eastern merupakan kategori kursus yang memperkenalkan cita rasa khas dari kawasan Timur Tengah dan sekitarnya. Peserta akan mempelajari resep seperti kebab, hummus, shawarma, dan roti pita dengan pendekatan autentik. Setiap sesi membahas pemilihan bahan, penggunaan rempah seperti jintan, kapulaga, dan kayu manis, serta teknik memanggang yang khas. Kursus ini juga menjelaskan filosofi di balik makanan Timur yang kaya rasa namun tetap seimbang. Cocok bagi Anda yang ingin mengeksplorasi keunikan kuliner oriental dan memperkaya keterampilan memasak lintas budaya.");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6,
                column: "Description",
                value: "Hot Drinks merupakan kategori kursus yang berfokus pada minuman panas seperti kopi, teh, cokelat hangat, dan minuman herbal. Peserta akan belajar teknik penyeduhan, proporsi bahan, serta cara menciptakan aroma dan rasa yang konsisten. Kursus ini juga membahas dasar latte art, pembuatan sirup alami, dan kombinasi rempah yang cocok untuk minuman hangat. Sangat cocok bagi pecinta kopi, barista pemula, atau pengusaha kedai minuman. Anda akan memahami bagaimana suhu, waktu seduh, dan bahan memengaruhi cita rasa setiap racikan minuman.");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7,
                column: "Description",
                value: "Junkfood merupakan kategori yang menghadirkan kursus memasak berbagai makanan cepat saji seperti burger, pizza, hotdog, dan kentang goreng. Peserta akan diajarkan cara membuat versi homemade yang lebih sehat tanpa kehilangan cita rasa khasnya. Kelas ini membahas pembuatan roti burger, saus spesial, hingga pengolahan daging dan sayuran dengan teknik praktis. Kursus ini juga cocok untuk pelaku bisnis kuliner cepat saji yang ingin meningkatkan kualitas dan tampilan produk. Setiap resep dirancang agar mudah diterapkan di dapur rumah maupun usaha kecil.");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8,
                column: "Description",
                value: "Western merupakan kategori makanan yang berasal dari budaya kuliner Eropa dan Amerika. Hidangannya banyak menggunakan bahan utama seperti daging sapi, ayam, kentang, roti, serta keju. Cita rasanya cenderung kaya dan gurih dengan teknik memasak seperti panggang, rebus, dan bakar. Contoh makanan Western antara lain steak, pasta, burger, pizza, dan salad. Makanan ini sering disajikan dengan saus khas seperti BBQ, mushroom sauce, atau creamy sauce. Western food juga identik dengan porsi besar dan tampilan modern yang menggugah selera, cocok untuk santapan keluarga maupun acara formal.");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Sushi Salmon with Mentai menghadirkan kombinasi sempurna antara kesegaran salmon dan kelembutan nasi sushi khas Jepang. Potongan salmon dibakar perlahan di atas nasi yang telah dibumbui cuka beras, lalu dilapisi dengan saus mentai creamy berbasis mayones dan telur ikan. Aroma panggangan yang lembut berpadu dengan rasa gurih, pedas, dan manis menciptakan harmoni rasa yang memanjakan lidah. Hidangan ini cocok untuk siapa pun yang ingin menikmati cita rasa Jepang modern dengan sentuhan fusion. Dalam kelas ini, peserta akan belajar cara memilih salmon berkualitas, menyiapkan saus mentai yang seimbang, serta memanggang hingga menghasilkan tekstur sempurna di setiap gigitannya.");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Terinspirasi dari ramen legendaris asal Jepang, Ichiraku Ramen menawarkan pengalaman menyantap semangkuk ramen otentik dengan kuah kaldu yang dimasak selama berjam-jam. Kuah gurihnya berasal dari rebusan tulang dan rempah alami yang menghasilkan rasa umami mendalam, berpadu dengan mie kenyal dan topping seperti chashu, telur lembut, serta nori. Kelas ini mengajarkan rahasia pembuatan kuah ramen yang kaya rasa dan teknik pengolahan mie agar tetap kenyal. Nikmati pengalaman memasak dan menciptakan ramen yang tidak hanya lezat tetapi juga menghangatkan hati, seolah sedang bersantap di kedai Ichiraku asli Jepang.");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "Rendang Sapi merupakan ikon kuliner Minangkabau yang terkenal hingga mancanegara. Daging sapi dimasak dalam santan kental dan rempah seperti serai, lengkuas, jahe, dan daun jeruk selama berjam-jam hingga bumbu meresap sempurna. Proses panjang ini menghasilkan tekstur empuk dengan lapisan rasa gurih, pedas, dan manis yang kaya. Dalam kelas ini, peserta akan mempelajari rahasia memasak rendang asli Padang — mulai dari pemilihan daging, penumisan bumbu, hingga teknik “mengeringkan” santan tanpa gosong. Rasakan kepuasan menciptakan rendang yang wangi dan berlapis rasa, simbol kekayaan kuliner Indonesia sejati.");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 4,
                column: "Description",
                value: "Paket lengkap Pempek Palembang menyajikan berbagai varian seperti kapal selam, lenjer, adaan, dan kulit, semuanya dibuat dari campuran ikan tenggiri segar dan sagu berkualitas. Teksturnya kenyal dan gurih, semakin nikmat dengan siraman kuah cuko asam pedas yang segar dan menggugah selera. Kelas ini akan mengajarkan teknik mengolah ikan agar menghasilkan pempek yang kenyal sempurna, serta cara meracik cuko dengan keseimbangan rasa asam, manis, dan pedas khas Palembang. Sempurna bagi pecinta kuliner Nusantara yang ingin menghadirkan cita rasa Sumatera Selatan di dapur sendiri.");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 5,
                column: "Description",
                value: "Soto Banjar Limau Kuit merupakan sup khas Kalimantan Selatan dengan kuah bening berbumbu rempah lembut. Aroma khas dari limau kuit memberikan sensasi segar yang membedakannya dari soto daerah lain. Disajikan dengan ayam suwir, telur rebus, dan lontong, soto ini menghadirkan cita rasa hangat dan menenangkan. Dalam kelas ini, Anda akan mempelajari cara membuat kaldu ayam bening namun kaya rasa, serta bagaimana menyeimbangkan aroma rempah dan asam dari limau kuit. Hasilnya, soto tradisional yang segar, harum, dan penuh karakter khas Banjar.");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 6,
                column: "Description",
                value: "Tom Yum adalah sup asam pedas khas Thailand yang menjadi favorit di seluruh dunia. Kuahnya terbuat dari kaldu udang berpadu dengan serai, daun jeruk, galangal, cabai, dan air jeruk nipis yang memberikan rasa segar luar biasa. Potongan udang dan jamur menambah kekayaan tekstur dan rasa. Kelas ini mengajarkan cara menyeimbangkan rasa pedas, asam, dan gurih khas Tom Yum, serta rahasia membuat aroma harum tanpa rasa getir. Peserta akan belajar langsung menciptakan sup Thailand autentik yang memikat dari suapan pertama hingga terakhir.");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 7,
                column: "Description",
                value: "Takoyaki adalah jajanan khas Osaka yang berbentuk bola-bola adonan berisi potongan gurita lembut. Bagian luarnya renyah sementara dalamnya lembut dan creamy. Disajikan dengan saus takoyaki, mayones, dan taburan bonito flakes, takoyaki memberikan sensasi lezat yang khas dan menggoda. Dalam kelas ini, peserta akan diajarkan teknik memanggang takoyaki agar matang merata, tidak gosong, dan tetap lembut di dalam. Pelajari rahasia menciptakan takoyaki otentik yang selalu jadi favorit di festival Jepang dan kedai street food ternama.");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 8,
                column: "Description",
                value: "Jajangmyeon merupakan mie saus hitam khas Korea yang terbuat dari pasta kedelai fermentasi, disajikan dengan daging cincang dan sayuran. Rasa sausnya unik — perpaduan gurih, manis, dan sedikit pahit yang menambah kedalaman rasa di setiap gigitan. Teksturnya lembut dan mengenyangkan. Melalui kelas ini, Anda akan mempelajari cara membuat saus chunjang dari nol, menumis bahan hingga menghasilkan warna dan rasa sempurna, serta menyajikan jajangmyeon dengan tampilan menarik ala restoran Korea.");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 9,
                column: "Description",
                value: "Sate Padang terkenal dengan bumbunya yang kental dan kaya rempah. Daging sapi empuk dibakar di atas bara hingga harum, lalu disiram kuah kuning berbumbu kuat khas Minang. Perpaduan daging, kuah, dan lontong menciptakan sensasi rasa yang kuat dan menggugah selera. Peserta akan belajar rahasia pembuatan bumbu kental khas Padang dan teknik memanggang sate agar tetap juicy. Kelas ini menghadirkan pengalaman memasak sate autentik dari ranah Minang yang aromanya menggoda sejak pertama kali dimasak.");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 10,
                column: "Description",
                value: "Strawberry Float adalah minuman segar yang memadukan soda, sirup stroberi, dan es krim vanilla di atasnya. Perpaduan antara rasa manis dan asam berpadu dengan sensasi dingin yang menyegarkan. Minuman ini tampak cantik dan menggoda dengan gradasi warna merah muda yang cerah. Dalam kelas ini, peserta akan belajar cara menciptakan tampilan float yang menarik serta menyeimbangkan rasa manis agar tidak berlebihan. Sempurna untuk minuman penutup atau sajian spesial di hari panas.");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 11,
                column: "Description",
                value: "Chocolate Cookies klasik ini dibuat dari bahan-bahan berkualitas dengan campuran cokelat leleh dan choco chips di setiap gigitan. Teksturnya renyah di luar, namun tetap lembut dan sedikit chewy di dalam. Setiap cookies memancarkan aroma cokelat yang harum dan menenangkan. Di kelas ini, Anda akan mempelajari teknik pengadonan, pengovenan, dan cara menjaga kelembutan cookies setelah dingin. Hasilnya, cookies sempurna yang menggoda siapa pun untuk mengambil lagi dan lagi.");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 12,
                column: "Description",
                value: "Green Tea Cheesecake adalah perpaduan lembut antara cheesecake klasik dan aroma matcha yang menenangkan. Rasa manis dan pahitnya berpadu seimbang, menciptakan sensasi elegan di lidah. Teksturnya halus, lembut, dan lumer di mulut. Dalam kelas ini, peserta akan belajar cara mencampur matcha agar tidak pahit serta teknik memanggang cheesecake yang lembut tanpa retak. Hidangan ini sempurna untuk pencinta dessert dengan cita rasa Jepang modern.");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 13,
                column: "Description",
                value: "Spaghetti Bolognese menghadirkan cita rasa klasik Italia yang tak lekang oleh waktu. Saus daging cincang dimasak perlahan bersama tomat segar, bawang, dan rempah aromatik hingga menghasilkan rasa gurih yang kaya. Pasta al dente berpadu sempurna dengan sausnya yang kental dan beraroma harum. Kelas ini mengajarkan cara menyiapkan saus bolognese otentik serta trik memasak pasta dengan tingkat kematangan ideal. Setiap hidangan akan membawa Anda seolah sedang bersantap di trattoria khas Italia.");

            migrationBuilder.UpdateData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 2,
                column: "TotalPaid",
                value: 200000m);

            migrationBuilder.UpdateData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 3,
                column: "TotalPaid",
                value: 600000m);

            migrationBuilder.UpdateData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 4,
                column: "TotalPaid",
                value: 150000m);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$o4ebI7EnA0G0T6xlHVlnJOb2exYXI6vyLVjafHXGBOIEPEi8tNmmO");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "Password",
                value: "$2a$11$N8hbaz.j4nL4/XJhTUwS5.rb2xl2FjWiZ5JuCG/j9/MNS/AdqSTUi");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "Password",
                value: "$2a$11$VAKvMteSRQbWCiJqim.MfuIU/JlU6VCOTTw2KMJqxTBfJCfHQF95y");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "Password",
                value: "$2a$11$VqNJT6XHNg2A9jAun0mbcee7m0QkXruTgHv6T6vfwXTckV4qRXcI2");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "Password",
                value: "$2a$11$PeqPe/WXJTSu6xiQCKRA8uCD6l6dybeEKFi/Pf63MucPc9HsPBQVC");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                column: "Password",
                value: "$2a$11$TUHc/5yJF1BA3yTZMX323.WJsXC0UeUM3EJfqlDeZ4FG5qS7wksyW");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                column: "Password",
                value: "$2a$11$QobUvGbLPJougi8wvDYNMOD7GMG89fWL1RYRYvMgrQHq0XFZT8owi");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Courses",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                comment: "Detailed Course Description",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldMaxLength: 255,
                oldComment: "Detailed Course Description");

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Categories",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                comment: "Detailed Category Description",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldMaxLength: 255,
                oldComment: "Detailed Category Description");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                column: "Description",
                value: "Courses related to Asian Food");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                column: "Description",
                value: "Courses related to Cold Drink");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                column: "Description",
                value: "Courses Related to cookies");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                column: "Description",
                value: "Courses related to Dessert");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                column: "Description",
                value: "Courses related to Eastern Food");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6,
                column: "Description",
                value: "Courses Related to Hot Drinks");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7,
                column: "Description",
                value: "Courses Related to Junkfood");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8,
                column: "Description",
                value: "Courses Related to Western");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1,
                column: "Description",
                value: "Learn the basics of Cooked Sushi Salmon with Mentai");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2,
                column: "Description",
                value: "Deep dive into Cooked Ichiraku ramen.");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 3,
                column: "Description",
                value: "Master Cooked Rendang Sapi From Padang");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 4,
                column: "Description",
                value: "Master Cooked Pempek Palembang");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 5,
                column: "Description",
                value: "Master Cooked Soto Banjar Limau Kuit");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 6,
                column: "Description",
                value: "Master Cooked Tom Yum Thailand");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 7,
                column: "Description",
                value: "Master Cooked Takoyaki Octopus");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 8,
                column: "Description",
                value: "Master Cooked Jajangmeyon");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 9,
                column: "Description",
                value: "Master Cooked Sate Padang");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 10,
                column: "Description",
                value: "Master Cooked Strawberry Float");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 11,
                column: "Description",
                value: "Master Cooked Chocholate Cookies");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 12,
                column: "Description",
                value: "Master Cooked Green Tea Cheesecake");

            migrationBuilder.UpdateData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 13,
                column: "Description",
                value: "Master Cooked Italian Spaghetti Bolognese");

            migrationBuilder.UpdateData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 2,
                column: "TotalPaid",
                value: 300000m);

            migrationBuilder.UpdateData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 3,
                column: "TotalPaid",
                value: 250000m);

            migrationBuilder.UpdateData(
                table: "Invoices",
                keyColumn: "InvoiceId",
                keyValue: 4,
                column: "TotalPaid",
                value: 400000m);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Password",
                value: "$2a$11$CKD.J6znSqpCNulTu7nfqOrUO0.uGjD2UhJlFArr0UTBFxIsJ/fR2");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "Password",
                value: "$2a$11$qK4NPttOZkDgFirJ99MdlugoQ2vcfaZ0cv25akBV1wWks6.dP1CgS");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "Password",
                value: "$2a$11$gC.n2abeX8VWt66yDRLWU.MEYTBP/FivZUiME2N2syCKwgvxfwgCW");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "Password",
                value: "$2a$11$4ytJmu0kOzG1G22coHbNNO3GaDVOv2sbC7xdO5x0tZAWFf2bn179q");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "Password",
                value: "$2a$11$tnRzPgwZpFwsgneLEfdU../fIPN3Bx1prNxfYuNZQ1ZqZjL2NfY8W");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                column: "Password",
                value: "$2a$11$.IoprWS5wRYc3V23gzfNsey9qJ3zz5H0EE/SVWS/IZPmdhMk2fF/i");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 7,
                column: "Password",
                value: "$2a$11$2oA/v5dXDqvtLGk1MGLuieKdxn9tXGiIQCDjezfPT/sWqvz3p7/Y.");
        }
    }
}
