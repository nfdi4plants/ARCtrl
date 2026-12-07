[<AutoOpenAttribute>]
module BaseJsonTests

open TestingUtils
open ARCtrl.Json



let createBaseJsonTests (name:string) (createObj: unit -> 'A) (toJson: unit -> 'A -> string) (fromJson: string -> 'A) (schemaValidation : Validation.ValidateFunction option) (detailedCompareFunc: option<'A -> 'A -> unit>) =
    let name = if name = "" then "baseTests" else $"baseTests - {name}"
    testList name [

        if detailedCompareFunc.IsSome then
            testCase "detailed" <| fun _ ->
                let obj = createObj()
                let json = toJson () obj
                let actual = fromJson json
                let expected = createObj()
                detailedCompareFunc.Value actual expected

        testCase "roundabout" <| fun _ ->
            let obj = createObj()
            let json = toJson () obj
            let actual = fromJson json
            let expected = createObj()
            Expect.equal actual expected ""

        if schemaValidation.IsSome then
            testAsync "WriterSchemaCorrectness" {
                let obj = createObj()
                let json = toJson () obj
                let! validation = schemaValidation.Value json
                let errorList = validation.GetErrors() |> Array.fold (fun acc x -> acc + x + "\n") ""
                Expect.isTrue validation.Success $"Object did not match schema: {errorList}"
            }
    ]

// https://github.com/nfdi4plants/ARCtrl/issues/520
/// Tests that the json type and the file type are written to the top level of the default and the compressed json
let createJsonFileInfoTests (createObj: unit -> 'A) (toJson: unit -> 'A -> string) (toCompressedJson: option<unit -> 'A -> string>) (fileType : string) =
    let fileInfoDecoder =
        Thoth.Json.Core.Decode.object (fun get ->
            get.Optional.Field "jsonType" Thoth.Json.Core.Decode.string,
            get.Optional.Field "fileType" Thoth.Json.Core.Decode.string
        )
    testList "fileInfo" [

        testCase "core" <| fun _ ->
            let json = createObj() |> toJson ()
            let actualJsonType, actualFileType = Decode.fromJsonString fileInfoDecoder json
            Expect.equal actualJsonType (Some "arctrl") "json type"
            Expect.equal actualFileType (Some fileType) "file type"

        if toCompressedJson.IsSome then
            testCase "compressed" <| fun _ ->
                let json = createObj() |> toCompressedJson.Value ()
                let actualJsonType, actualFileType = Decode.fromJsonString fileInfoDecoder json
                Expect.equal actualJsonType (Some "compressed") "json type"
                Expect.equal actualFileType (Some fileType) "file type"
    ]