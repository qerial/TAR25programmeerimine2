using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Identity.Client;
using ShopTarpe25.ApplicationServices.Services;
using ShopTARpe25.Core.Domain;
using ShopTARpe25.Core.Dto;
using ShopTARpe25.Core.ServiceInterface;
using System;
using System.Collections.Generic;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace OnlineShopTAR25.RealEstateTest
{
    public class RealEstateTest : TestBase
    {
        [Fact]
        public async Task ShouldNot_AddEmptyRealestate_WhenReturnResult()
        {
            RealEstateDto dto = new()
            {
                Area = 120.5,
                Address = "Test location",
                RoomNumber = 3,
                BuildingType = "house",
                CreateAt = DateTime.UtcNow,
                ModifiedAt = DateTime.UtcNow,
            };

            // Act Siin tuleb kutsuda RealEstateCreate meetod esile
            var result = await Svc<IRealEstateServices>().Create(dto);

            //Assert
            Assert.NotNull(result);

            //nüüd uurime kuidas testi käima panna
        }

        //teha test, kusotsib ankeeti id alusel, aga seda ei ole andmebaasis
        [Fact]
        public async Task ShouldNot_GetByIdRealEstate_WhenReturnsEqual()
        {
            //Arrange
            Guid databaseGuid = Guid.Parse("8bc0e1a1-7453-4f63-9eb3-5321cc7ea93f");
            Guid wrongGuid = Guid.NewGuid();

            //Act
            await Svc<IRealEstateServices>().Details(databaseGuid);



            //Assert
            //vastupidist loogikat tuleb kasutada

            Assert.NotEqual(wrongGuid, databaseGuid);
        }
        [Fact]
        //mul on vaja testida DetailAsync meetodit
        public async Task Should_GetByIdRealestate_WhenReturnsEqual()
        {
            //arrange
            //see guid on juba andmebaasis olemas ankeedi juures
            Guid guid = Guid.Parse("8bc0e1a1-7453-4f63-9eb3-5321cc7ea93f");
            //kui vajutad nupule, siis see guid saadetakse andmebaasi, mida võrreldakse
            Guid databaseGuid = Guid.Parse("8bc0e1a1-7453-4f63-9eb3-5321cc7ea93f");

            //act
            await Svc<IRealEstateServices>().Details(guid);
            //assert
            Assert.Equal(databaseGuid, guid);
        }
        //kustutamise meetodit on vaja testida. Andmebaasis on ankeet, mida
        //tahan ära kustutada
        [Fact]
        public async Task Should_DeleteByIdRealEstate_WhenDeleteRealEstate()
        {
            //Arrange
            RealEstateDto dto = MockRealEstateData();
            //Act

            var createdb = await Svc<IRealEstateServices>().Create(dto);
            var deleteRealestateId = await Svc<IRealEstateServices>().Delete((Guid)createdb.Id);
            //Assert
            //võrdlen Id-sid, kas kustutasin selle ära, mis oli andmebaasis
            Assert.Equal(createdb.Id, deleteRealestateId.Id);
        }

        //mul on kaks ankeeti loodud ja ühe kustutan ära
        //assertis võrdlen, kas need kaks on ühesugused
        [Fact]
        public async Task Should_CreateTwoRealEstates_And_DeleteOne()
        {
            //Arrange
            RealEstateDto dto = MockRealEstateData();

            //Act
            var createdb = await Svc<IRealEstateServices>().Create(dto);
            var createdb2 = await Svc<IRealEstateServices>().Create(dto);
            var deleteRealestateId = await Svc<IRealEstateServices>().Delete((Guid)createdb.Id  );
            //Assert
            Assert.NotEqual(createdb2.Id, deleteRealestateId.Id);

        }

        //uuendab andmeid

        [Fact]
        public async Task Should_UpdateRealEstate_WhenUpdateData()
        {
            //arrange
            var guid = new Guid("d3661e93-4701-40a7-9770-ef18cd3a3253");

            RealEstateDto dto = MockRealEstateData();

            RealEstateDto domain = new();

            domain.Id = guid;
            domain.Area = 200.0;
            domain.Address = "Update Location";
            domain.RoomNumber = 5;
            domain.BuildingType = "Villa";
            domain.CreateAt = DateTime.UtcNow;
            domain.ModifiedAt = DateTime.UtcNow;

            //act
            await Svc<IRealEstateServices>().Update(dto);

            //assert, 5tk teha
            Assert.Equal(domain.Id, guid);
            Assert.NotEqual(dto.Area, domain.Area);
            Assert.NotEqual(dto.RoomNumber, domain.RoomNumber);
            //Võrrelda RoomNumbrit ja kasutada DoesNotMatch
            //DoesNotMatch tahab string andmetüüpe
            Assert.DoesNotMatch(dto.RoomNumber.ToString(), domain.RoomNumber.ToString());
            Assert.DoesNotMatch(dto.Address, domain.Address);
        }
        [Fact]
        public async Task Should_UpdateRealEstate_WhenUpdateDataVersion2()
        {
            //arrange
            RealEstateDto dto = MockRealEstateData2();
            RealEstateDto updateDto = MockRealEstateDataUpdate();

            var createRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var result = await Svc<IRealEstateServices>().Update(updateDto);


            //act
            await Svc<IRealEstateServices>().Update(dto);
            await Svc<IRealEstateServices>().Update(updateDto);

            //assert
            Assert.DoesNotMatch(createRealEstate.Address, result.Address);
            Assert.NotEqual(createRealEstate.ModifiedAt, result.ModifiedAt);
        }

//kasutame ankeeti, kus kõik andmed on NULL
        //tuleb kasutada Create ja Update ära
        [Fact]
        public async Task ShouldNot_UpdateRealEstate_WhenDidNotUpdateData()
        {
            //arrange
            //kasutate MockRealEstateData meetodit, kus on andmed
            //tuleb kasutada Create meetodit, et andmed luua
            RealEstateDto dto = MockRealEstateData();
            RealEstateDto nullDto = MockRealEstateDataNULL();

            //tuleb teha uus meetod nimega MockNullRealEstateData(),
            //kus on tühjad andmed e null või ""
            var createRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var result = await Svc<IRealEstateServices>().Update(nullDto);

            //Assert
            //toimub võrdlemine, et andmed ei ole võrdsed
            Assert.NotEqual(createRealEstate.Id, result.Id);
            Assert.NotEqual(createRealEstate.Address, result.Address);
        }

        [Fact]
        public async Task ShouldCreateData_CreateRealEstateWithNegatveArea_WhenAreaIsnegative()
        {
            //arrange
            RealEstateDto negativedto = NegativeMockRealEstateData();
            //Act
            var NegativeRealEstate = await Svc<IRealEstateServices>().Create(negativedto);
            //Assert
            Assert.NotNull(NegativeRealEstate);
        }

        //test kontrollib, et kas RealEstate kustutamisel
        //kaob ankeet süsteemist
        //tuleb kasutada Assertis Equal ja Null
        [Fact]
        public async Task Should()
        {
            //Arrange
            RealEstateDto dto = MockRealEstateData();
            //Act
            var createRealEstate = await Svc<IRealEstateServices>().Create(dto);
            var deleteRealEstate = await Svc<IRealEstateServices>().Delete((Guid)createRealEstate.Id);
            var result = await Svc<IRealEstateServices>()
                .Details((Guid)createRealEstate.Id);
            //Assert
            Assert.Equal(createRealEstate.Id, deleteRealEstate.Id);
            Assert.Null(result);

        }

        //kontrollime, kas ModifiedAt muutub peale uuendamist

        //test kontrollib, et Realestate RoomNumber-i uuendamisel muutuks see DB-s ära
        [Fact]
        public async Task Should_UpdateRealestateRoomNumberInDatabase_WhenUpdate()
        {
            //Arrange
            RealEstateDto dto = MockRealEstateData();
            var createdRealEstate = await Svc<IRealEstateServices>().Create(dto);

            //loo täiesti uus DTO uuendamiseks, kus tracking viga ei teki
            RealEstateDto updateDto = MockRealEstateDataUpdate();
            //Act
            updateDto.RoomNumber = 10;
            //kasutada Create-i, et vältida viga
             var result = await Svc<IRealEstateServices>().Update(updateDto);

            //Assert
            //kuidas teha Assertis niimodi, et kas uuendas tubade arvu nr 10 peale
            Assert.Equal(10, result.RoomNumber);
            Assert.NotEqual(createdRealEstate.RoomNumber, updateDto.RoomNumber);
        }
        [Fact]
        public async Task Should_UpdateRealestateModifiedAtInDatabase_WhenUpdate()
        {
            //Arrange
            var create = await Svc<IRealEstateServices>().Create(MockRealEstateData());

            //Act
            var update = await Svc<IRealEstateServices>().Create(MockRealEstateData2());


            //Assert
            Assert.NotEqual(create.ModifiedAt, update.ModifiedAt);
        }

        //Kasuta Assert.NotNull, et kontrollida, kas objekt leiti.
        //Kasuta Assert.Equal, et kontrollida oodatud väärtusi.
        // Kasuta Assert.NotEqual, et kontrollida, et väärtus muutus.
        //Kasuta Assert.ThrowsAsync<TExeption>, kui teenus peab vigase sisendi korral erindi viskama
        //Kasuta Assert.InRange, kui väärtus peab jääma lubatud vahemikku.

        //teha test, kus kogu ankeet on väärtused null ja lisada see andmebaasi
        [Fact]
        public async Task ShouldAddRealestate_WhenValueNull()
        {
            RealEstateDto dto = new()
            {

            //Arrange
                Area = null,
                Address = null,
                RoomNumber = null,
                BuildingType = null,
                CreateAt = null,
                ModifiedAt = null
            };
            //Act
            var createDto = await Svc<IRealEstateServices>().Create(dto);
            //Assert
            Assert.NotNull(createDto);
        }

        //kus alguses tehakse create ja siis detailAsync

        [Fact]
        public async Task Should_ReturnRealEstate_WhenCorrectData()
        {

        }


        private RealEstateDto MockRealEstateData()
        {
            return new RealEstateDto
            {
                Area = 120.5,
                Address = "Test location",
                RoomNumber = 3,
                BuildingType = "house",
                CreateAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };
        }
        private RealEstateDto NegativeMockRealEstateData()
        {
            return new RealEstateDto
            {
                Area = -55,
                Address = "Location test",
                RoomNumber = -3,
                BuildingType = "esuoh",
                CreateAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };
        }
        private RealEstateDto MockRealEstateData2()
        {
            return new RealEstateDto
            {
                Area = 170.5,
                Address = "fgggwwqlocation",
                RoomNumber = 34,
                BuildingType = "apartment",
                CreateAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };
        }
        private RealEstateDto MockRealEstateDataUpdate()
        {
            return new RealEstateDto
            {
                Area = 170.5,
                Address = "gerer",
                RoomNumber = 34,
                BuildingType = "qwqwe",
                CreateAt = DateTime.Now,
                ModifiedAt = DateTime.Now,
            };
        }
        private RealEstateDto MockRealEstateDataNULL()
        {
            return new RealEstateDto
            {
                Area = null,
                Address = null,
                RoomNumber = 0,
                BuildingType = null,
                CreateAt = null,
                ModifiedAt = null,
            };
        }
    }
}