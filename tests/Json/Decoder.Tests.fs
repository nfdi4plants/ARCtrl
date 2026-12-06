module Tests.Decoder

open TestingUtils
open ARCtrl
open ARCtrl.Json

module private TestHelper =

    open Thoth.Json.Core

    type Person = {
      Name: string
      Age: int
      Gender: string
    }

    let encoder (person: Person) =
      Encode.object [
        "name", Encode.string person.Name
        "age", Encode.int person.Age
        "gender", Encode.string person.Gender
      ]

    let decoder : Decoder<Person> =
      Decode.object (fun get ->
        {
          Name = get.Optional.Field "name" Decode.string |> Option.defaultValue ""
          Age = get.Optional.Field "age" Decode.int |> Option.defaultValue 0
          Gender = get.Optional.Field "gender" Decode.string |> Option.defaultValue ""
        }
      )

open TestHelper

let private tests_NoAdditionalProperties = testList "NoAdditionalProperties" [
    testCase "ensure" <| fun _ ->
        let person = {Name="Kevin"; Age = 30; Gender = "Male"}
        let jsonStr = encoder person |> Encode.toJsonString 0
        let person2 = Decode.fromJsonString decoder jsonStr       
        Expect.equal person2 person ""
    testCase "fail" <| fun _ ->
        let person = {Name="Kevin"; Age = 30; Gender = "Male"}
        let decoder = decoder |> Decode.noAdditionalProperties ["name"; "age"]
        let jsonStr = encoder person |> Encode.toJsonString 0
        let person2 = fun () -> Decode.fromJsonString decoder jsonStr |> ignore
        Expect.throws person2 ""
    testCase "success" <| fun _ ->
        let person = {Name="Kevin"; Age = 30; Gender = "Male"}
        let decoder = decoder |> Decode.noAdditionalProperties ["name"; "age"; "gender"]
        let jsonStr = encoder person |> Encode.toJsonString 0
        let person2 = Decode.fromJsonString decoder jsonStr
        Expect.equal person2 person ""
]

// https://github.com/nfdi4plants/ARCtrl/issues/520
let private tests_JsonFileInfo = testList "JsonFileInfo" [
    testCase "core" <| fun _ ->
        let json = ArcAssay.init("MyAssay").ToJsonString()
        let actual = Decode.fromJsonString JsonFileInfo.decoder json
        Expect.equal actual.JsonType (Some JsonFileInfo.JsonType.ARCtrl) "json type"
        Expect.equal actual.FileType (Some JsonFileInfo.FileType.Assay) "file type"
    testCase "compressed" <| fun _ ->
        let json = ArcStudy.init("MyStudy").ToCompressedJsonString()
        let actual = Decode.fromJsonString JsonFileInfo.decoder json
        Expect.equal actual.JsonType (Some JsonFileInfo.JsonType.Compressed) "json type"
        Expect.equal actual.FileType (Some JsonFileInfo.FileType.Study) "file type"
    testCase "isa has no file info" <| fun _ ->
        let json = ArcAssay.init("MyAssay").ToISAJsonString()
        let actual = Decode.fromJsonString JsonFileInfo.decoder json
        Expect.isNone actual.JsonType "json type"
        Expect.isNone actual.FileType "file type"
    testCase "json array has no file info" <| fun _ ->
        let json = Templates.toJsonString 0 [|Template.init("MyTemplate")|]
        let actual = Decode.fromJsonString JsonFileInfo.decoder json
        Expect.isNone actual.JsonType "json type"
        Expect.isNone actual.FileType "file type"
    testCase "json without file info can still be read" <| fun _ ->
        let json = """{"Identifier":"MyAssay"}"""
        let info = Decode.fromJsonString JsonFileInfo.decoder json
        Expect.isNone info.JsonType "json type"
        Expect.isNone info.FileType "file type"
        let actual = ArcAssay.fromJsonString json
        Expect.equal actual (ArcAssay.init("MyAssay")) "assay"
]

let main = testList "Decoder" [
    tests_NoAdditionalProperties
    tests_JsonFileInfo
]

