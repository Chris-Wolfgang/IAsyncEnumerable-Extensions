window.BENCHMARK_DATA = {
  "lastUpdate": 1798352035002,
  "repoUrl": "https://github.com/Chris-Wolfgang/IAsyncEnumerable-Extensions",
  "entries": {
    "Mutation score": [
      {
        "commit": {
          "author": {
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang",
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com"
          },
          "committer": {
            "name": "GitHub",
            "username": "web-flow",
            "email": "noreply@github.com"
          },
          "id": "9edfabefcde0d2192fae37623033c5d4df1c12d8",
          "message": "chore: take the template's remaining .gitignore entries (#452)\n\n* chore: take the template's remaining .gitignore entries\n\nAdditive: the entries this repository did not already have are appended with\nthe template's own comments, and nothing it does have is touched. A wholesale\ncopy would drop repo-specific entries and could move a !negation relative to\nthe pattern it exempts.\n\n  _site/                     DocFX output at any depth, not just\n                             docfx_project/_site/\n  docfx_project/api/*.yml    metadata docfx generates per public type; the\n                             hand-written index.md and README.md stay tracked\n  *.template                 the sidecars scripts/upgrade.ps1 writes for files\n                             needing a manual merge - resolve and delete them,\n                             never commit them\n\nChecked before appending: no tracked file in this repository matches any of\nthe new patterns.\n\nCo-Authored-By: Claude Opus 5 <noreply@anthropic.com>\n\n* docs(changelog): take the template's fragment README (repo-template#630) (#451)\n\nTwo additions: a label added after the fragment check ran does not reach a re-run (the re-run replays the original payload - push a commit instead), and the list of src/ files that never need a fragment (nested .editorconfig, globalconfig/ruleset/DotSettings, PublicAPI baselines) - the rule this repository's changelog.ps1 already implements.\n\nCo-authored-by: Claude Fable 5.1 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Opus 5 <noreply@anthropic.com>",
          "timestamp": "2026-09-22T22:56:25Z",
          "url": "https://github.com/Chris-Wolfgang/IAsyncEnumerable-Extensions/commit/9edfabefcde0d2192fae37623033c5d4df1c12d8"
        },
        "date": 1790489937025,
        "tool": "customBiggerIsBetter",
        "benches": [
          {
            "name": "Mutation score",
            "value": 100,
            "unit": "%"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang",
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com"
          },
          "committer": {
            "name": "GitHub",
            "username": "web-flow",
            "email": "noreply@github.com"
          },
          "id": "154123b4431bbeed9f0249ca053640842c2a4d54",
          "message": "fix: align Legacy namespaces with InspectCode CheckNamespace (#461)\n\n- Legacy csproj: RootNamespace = Wolfgang.Extensions.IAsyncEnumerable, the namespace the\n  package deliberately shares with the main package (clears code-scanning alert #464).\n- Legacy.Example: namespace LegacyExample -> Legacy.Example to match its folder (#463).\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-09-28T18:22:29Z",
          "url": "https://github.com/Chris-Wolfgang/IAsyncEnumerable-Extensions/commit/154123b4431bbeed9f0249ca053640842c2a4d54"
        },
        "date": 1791101412590,
        "tool": "customBiggerIsBetter",
        "benches": [
          {
            "name": "Mutation score",
            "value": 100,
            "unit": "%"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang",
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com"
          },
          "committer": {
            "name": "GitHub",
            "username": "web-flow",
            "email": "noreply@github.com"
          },
          "id": "019d297821482455e7f996a77166a10b5f8399ac",
          "message": "ci: sync Stage 1 coverage gate and build-pr.ps1 local tools from repo-template (#469)\n\n* ci: sync Stage 1 coverage gate and build-pr.ps1 local tools from repo-template\n\nStage 1 now runs every test project (integration included), records the\nassemblies that ran, fails \"Check for coverage files\" when tests ran but\nproduced no coverage, and fails the gate for an assembly that ran without a\ncoverage row (Chris-Wolfgang/repo-template#654).\n\nbuild-pr.ps1 runs ReportGenerator and DevSkim as pinned local tools through a\nRestore-LocalTools helper, and a DevSkim non-zero exit fails the step\n(Chris-Wolfgang/repo-template#656).\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* ci(pr): Stage 2 skips *.Tests.Integration.* after TFM discovery (repo-template#701)\n\nWindows runners cannot run the Linux containers integration suites need;\nStage 1 runs and gates them. A TFM no Linux stage runs is still reported.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-10-11T02:18:35Z",
          "url": "https://github.com/Chris-Wolfgang/IAsyncEnumerable-Extensions/commit/019d297821482455e7f996a77166a10b5f8399ac"
        },
        "date": 1791699529533,
        "tool": "customBiggerIsBetter",
        "benches": [
          {
            "name": "Mutation score",
            "value": 100,
            "unit": "%"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang",
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com"
          },
          "committer": {
            "name": "GitHub",
            "username": "web-flow",
            "email": "noreply@github.com"
          },
          "id": "68a91ba15a0c530cf9b0e6dd48dab4a34cadb81a",
          "message": "feat: add SlidingWindowAsync (overlapping fixed-size windows) (#500)\n\nYields a window of `windowSize` consecutive elements per source element once the\nfirst window is full; a shorter source yields nothing. A circular buffer holds the\ncurrent window and each yielded window is a fresh oldest-first array, so a kept\nwindow never changes.\n\nReturns IReadOnlyList<T>, unlike ChunkAsync's ICollection<T>: positional access is\nthe point of a window. ADR-0006 (Proposed) records the asymmetry.\n\nShips with unit tests, a runnable example, a README row and a changelog fragment.\n\nCloses #123\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-10-18T02:00:42Z",
          "url": "https://github.com/Chris-Wolfgang/IAsyncEnumerable-Extensions/commit/68a91ba15a0c530cf9b0e6dd48dab4a34cadb81a"
        },
        "date": 1792304251421,
        "tool": "customBiggerIsBetter",
        "benches": [
          {
            "name": "Mutation score",
            "value": 99.11,
            "unit": "%"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "name": "dependabot[bot]",
            "username": "dependabot[bot]",
            "email": "49699333+dependabot[bot]@users.noreply.github.com"
          },
          "committer": {
            "name": "GitHub",
            "username": "web-flow",
            "email": "noreply@github.com"
          },
          "id": "3006b765fbcbc504ce9ac7ec1206cbef3f10d4d2",
          "message": "build(deps): Bump the github-actions group with 4 updates (#562)\n\nBumps the github-actions group with 4 updates: [github/codeql-action/upload-sarif](https://github.com/github/codeql-action), [actions/setup-dotnet](https://github.com/actions/setup-dotnet), [github/codeql-action/init](https://github.com/github/codeql-action) and [github/codeql-action/analyze](https://github.com/github/codeql-action).\n\n\nUpdates `github/codeql-action/upload-sarif` from 4.39.1 to 4.39.2\n- [Release notes](https://github.com/github/codeql-action/releases)\n- [Changelog](https://github.com/github/codeql-action/blob/main/CHANGELOG.md)\n- [Commits](https://github.com/github/codeql-action/compare/9b3254085494b55a0f7c4c2b3d2d52cc712ce370...1fc58d04a4d4374f921bdac573c3811c240f9c26)\n\nUpdates `actions/setup-dotnet` from 6.0.0 to 6.1.0\n- [Release notes](https://github.com/actions/setup-dotnet/releases)\n- [Commits](https://github.com/actions/setup-dotnet/compare/a98b56852c35b8e3190ac28c8c2271da59106c68...0f4a354dd5547a28c70b7853dbd95d5b67886e73)\n\nUpdates `github/codeql-action/init` from 4.39.1 to 4.39.2\n- [Release notes](https://github.com/github/codeql-action/releases)\n- [Changelog](https://github.com/github/codeql-action/blob/main/CHANGELOG.md)\n- [Commits](https://github.com/github/codeql-action/compare/9b3254085494b55a0f7c4c2b3d2d52cc712ce370...1fc58d04a4d4374f921bdac573c3811c240f9c26)\n\nUpdates `github/codeql-action/analyze` from 4.39.1 to 4.39.2\n- [Release notes](https://github.com/github/codeql-action/releases)\n- [Changelog](https://github.com/github/codeql-action/blob/main/CHANGELOG.md)\n- [Commits](https://github.com/github/codeql-action/compare/9b3254085494b55a0f7c4c2b3d2d52cc712ce370...1fc58d04a4d4374f921bdac573c3811c240f9c26)\n\n---\nupdated-dependencies:\n- dependency-name: github/codeql-action/upload-sarif\n  dependency-version: 4.39.2\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: github-actions\n- dependency-name: actions/setup-dotnet\n  dependency-version: 6.1.0\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: github-actions\n- dependency-name: github/codeql-action/init\n  dependency-version: 4.39.2\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: github-actions\n- dependency-name: github/codeql-action/analyze\n  dependency-version: 4.39.2\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: github-actions\n...\n\nSigned-off-by: dependabot[bot] <support@github.com>\nCo-authored-by: dependabot[bot] <49699333+dependabot[bot]@users.noreply.github.com>\nCo-authored-by: Chris Wolfgang <210299580+Chris-Wolfgang@users.noreply.github.com>",
          "timestamp": "2026-11-08T02:25:29Z",
          "url": "https://github.com/Chris-Wolfgang/IAsyncEnumerable-Extensions/commit/3006b765fbcbc504ce9ac7ec1206cbef3f10d4d2"
        },
        "date": 1794142043397,
        "tool": "customBiggerIsBetter",
        "benches": [
          {
            "name": "Mutation score",
            "value": 100,
            "unit": "%"
          },
          {
            "name": "Mutation score (tests/Wolfgang.Extensions.IAsyncEnumerable.Legacy.Tests.Unit)",
            "value": 100,
            "unit": "%"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang",
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com"
          },
          "committer": {
            "name": "GitHub",
            "username": "web-flow",
            "email": "noreply@github.com"
          },
          "id": "be80a4f300346ad18c2194a8f20f6587eb265feb",
          "message": "build: add net11.0 to the package and the unit tests (#584)\n\nnet11.0 on the main package and both unit-test projects (with a net11.0 package slot matching net10.0), global.json on the 11.0 SDK (latestFeature never crosses a major), and a feature changelog fragment. Legacy package stays net462;netstandard2.0.\n\nRefs #570\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-14T21:49:43Z",
          "url": "https://github.com/Chris-Wolfgang/IAsyncEnumerable-Extensions/commit/be80a4f300346ad18c2194a8f20f6587eb265feb"
        },
        "date": 1794748984879,
        "tool": "customBiggerIsBetter",
        "benches": [
          {
            "name": "Mutation score (tests/Wolfgang.Extensions.IAsyncEnumerable.Legacy.Tests.Unit)",
            "value": 100,
            "unit": "%"
          },
          {
            "name": "Mutation score (tests/Wolfgang.Extensions.IAsyncEnumerable.Tests.Unit)",
            "value": 100,
            "unit": "%"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang",
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com"
          },
          "committer": {
            "name": "GitHub",
            "username": "web-flow",
            "email": "noreply@github.com"
          },
          "id": "15f319cb4b66f5791c4df08c4e633d64e26f5a4e",
          "message": "fix: grow ChunkAsync / SlidingWindowAsync buffers instead of pre-sizing (#612)\n\n* fix: grow ChunkAsync / SlidingWindowAsync buffers instead of pre-sizing\n\nChunkAsync allocated a full maxChunkSize array on the first element (and\nagain after every full chunk, even when the source then ended), and\nSlidingWindowAsync allocated T[windowSize] before the first MoveNextAsync.\nA huge size on a short source therefore failed with OutOfMemoryException\nwhere Enumerable.Chunk succeeds. Both now start at four elements and double\nup to the size, as Enumerable.Chunk does.\n\nAdds int.MaxValue and buffer-growth tests, a cancel-after-final-partial-chunk\ntest, a size-far-larger-than-source benchmark case, and corrects\ndocs/ALLOCATION-POLICY.md.\n\nCloses #603\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n* feat: add initialCapacity overloads to ChunkAsync and SlidingWindowAsync\n\nLike new List<T>(int): the working buffer starts at initialCapacity\ninstead of four and grows from there. Same chunks/windows as the\nexisting overloads. initialCapacity must be 1..maxChunkSize/windowSize,\nvalidated eagerly.\n\nCo-Authored-By: Claude Opus 5.5 <noreply@anthropic.com>\n\n---------\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-21T13:41:25Z",
          "url": "https://github.com/Chris-Wolfgang/IAsyncEnumerable-Extensions/commit/15f319cb4b66f5791c4df08c4e633d64e26f5a4e"
        },
        "date": 1795356010679,
        "tool": "customBiggerIsBetter",
        "benches": [
          {
            "name": "Mutation score (tests/Wolfgang.Extensions.IAsyncEnumerable.Legacy.Tests.Unit)",
            "value": 100,
            "unit": "%"
          },
          {
            "name": "Mutation score (tests/Wolfgang.Extensions.IAsyncEnumerable.Tests.Unit)",
            "value": 98.03,
            "unit": "%"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang",
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com"
          },
          "committer": {
            "name": "GitHub",
            "username": "web-flow",
            "email": "noreply@github.com"
          },
          "id": "3ed106400f605aa136080a5041f834e2a87a5989",
          "message": "test: record the last item before the early break in the DoAsync disposal test (S3267) (#796)\n\nThe loop body was a lone if/break, which S3267 reads as a filter. Recording\nthe last item seen and asserting it is 3 also proves the break happened\nwhere the test says.\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-11-28T21:43:41Z",
          "url": "https://github.com/Chris-Wolfgang/IAsyncEnumerable-Extensions/commit/3ed106400f605aa136080a5041f834e2a87a5989"
        },
        "date": 1795932856256,
        "tool": "customBiggerIsBetter",
        "benches": [
          {
            "name": "Mutation score (tests/Wolfgang.Extensions.IAsyncEnumerable.Legacy.Tests.Unit)",
            "value": 100,
            "unit": "%"
          },
          {
            "name": "Mutation score (tests/Wolfgang.Extensions.IAsyncEnumerable.Tests.Unit)",
            "value": 100,
            "unit": "%"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang",
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com"
          },
          "committer": {
            "name": "GitHub",
            "username": "web-flow",
            "email": "noreply@github.com"
          },
          "id": "fb858e55cc68131164bdfe4f8303d146757f4691",
          "message": "chore: clear the example and src analyzer notes (IDE0130, CA1852, RCS1181, MA0016) (#828)\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-06T03:36:03Z",
          "url": "https://github.com/Chris-Wolfgang/IAsyncEnumerable-Extensions/commit/fb858e55cc68131164bdfe4f8303d146757f4691"
        },
        "date": 1796537713604,
        "tool": "customBiggerIsBetter",
        "benches": [
          {
            "name": "Mutation score (tests/Wolfgang.Extensions.IAsyncEnumerable.Legacy.Tests.Unit)",
            "value": 100,
            "unit": "%"
          },
          {
            "name": "Mutation score (tests/Wolfgang.Extensions.IAsyncEnumerable.Tests.Unit)",
            "value": 100,
            "unit": "%"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "name": "dependabot[bot]",
            "username": "dependabot[bot]",
            "email": "49699333+dependabot[bot]@users.noreply.github.com"
          },
          "committer": {
            "name": "GitHub",
            "username": "web-flow",
            "email": "noreply@github.com"
          },
          "id": "b69178d6641d1c1eda70d03e07dbde931fa486ab",
          "message": "Bump the dotnet-dependencies group with 8 updates (#851)\n\nBumps docfx from 2.81.0 to 2.82.0\nBumps dotnet-reportgenerator-globaltool from 5.6.2 to 5.6.3\nBumps jetbrains.resharper.globaltools from 2026.3.0.2 to 2026.3.1\nBumps Meziantou.Analyzer from 3.0.344 to 3.0.352\nBumps Microsoft.Bcl.AsyncInterfaces from 11.0.0 to 11.0.1\nBumps Microsoft.NET.Test.Sdk from 18.12.0 to 18.13.0\nBumps Microsoft.VisualStudio.Threading.Analyzers from 18.12.1 to 18.13.4\nBumps xunit.v3.aot from 4.0.3 to 4.0.4\n\n---\nupdated-dependencies:\n- dependency-name: docfx\n  dependency-version: 2.82.0\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: dotnet-reportgenerator-globaltool\n  dependency-version: 5.6.3\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: jetbrains.resharper.globaltools\n  dependency-version: 2026.3.1\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Meziantou.Analyzer\n  dependency-version: 3.0.352\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.Bcl.AsyncInterfaces\n  dependency-version: 11.0.1\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.Bcl.AsyncInterfaces\n  dependency-version: 11.0.1\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.NET.Test.Sdk\n  dependency-version: 18.13.0\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.NET.Test.Sdk\n  dependency-version: 18.13.0\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.NET.Test.Sdk\n  dependency-version: 18.13.0\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.NET.Test.Sdk\n  dependency-version: 18.13.0\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: Microsoft.VisualStudio.Threading.Analyzers\n  dependency-version: 18.13.4\n  dependency-type: direct:production\n  update-type: version-update:semver-minor\n  dependency-group: dotnet-dependencies\n- dependency-name: xunit.v3.aot\n  dependency-version: 4.0.4\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n...\n\nSigned-off-by: dependabot[bot] <support@github.com>\nCo-authored-by: dependabot[bot] <49699333+dependabot[bot]@users.noreply.github.com>",
          "timestamp": "2026-12-12T03:22:29Z",
          "url": "https://github.com/Chris-Wolfgang/IAsyncEnumerable-Extensions/commit/b69178d6641d1c1eda70d03e07dbde931fa486ab"
        },
        "date": 1797142542179,
        "tool": "customBiggerIsBetter",
        "benches": [
          {
            "name": "Mutation score (tests/Wolfgang.Extensions.IAsyncEnumerable.Legacy.Tests.Unit)",
            "value": 100,
            "unit": "%"
          },
          {
            "name": "Mutation score (tests/Wolfgang.Extensions.IAsyncEnumerable.Tests.Unit)",
            "value": 100,
            "unit": "%"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "name": "Chris Wolfgang",
            "username": "Chris-Wolfgang",
            "email": "210299580+Chris-Wolfgang@users.noreply.github.com"
          },
          "committer": {
            "name": "GitHub",
            "username": "web-flow",
            "email": "noreply@github.com"
          },
          "id": "c31bbb04b6ed7cdcb6806ca31ad57546a9c7555f",
          "message": "docs(review): add the review flow map (#852)\n\nAreas, invariants and end-to-end flows that the thorough code review uses for this repository.\n\nCo-authored-by: Claude Opus 5.5 <noreply@anthropic.com>",
          "timestamp": "2026-12-16T03:50:57Z",
          "url": "https://github.com/Chris-Wolfgang/IAsyncEnumerable-Extensions/commit/c31bbb04b6ed7cdcb6806ca31ad57546a9c7555f"
        },
        "date": 1797747266957,
        "tool": "customBiggerIsBetter",
        "benches": [
          {
            "name": "Mutation score (tests/Wolfgang.Extensions.IAsyncEnumerable.Legacy.Tests.Unit)",
            "value": 100,
            "unit": "%"
          },
          {
            "name": "Mutation score (tests/Wolfgang.Extensions.IAsyncEnumerable.Tests.Unit)",
            "value": 100,
            "unit": "%"
          }
        ]
      },
      {
        "commit": {
          "author": {
            "name": "dependabot[bot]",
            "username": "dependabot[bot]",
            "email": "49699333+dependabot[bot]@users.noreply.github.com"
          },
          "committer": {
            "name": "GitHub",
            "username": "web-flow",
            "email": "noreply@github.com"
          },
          "id": "03452aa267e38676df50dfdc221f2cdfa16c7241",
          "message": "Bump the dotnet-dependencies group with 2 updates (#903)\n\nBumps dotnet-reportgenerator-globaltool from 5.6.3 to 5.6.4\nBumps Meziantou.Analyzer from 3.0.357 to 3.0.362\n\n---\nupdated-dependencies:\n- dependency-name: dotnet-reportgenerator-globaltool\n  dependency-version: 5.6.4\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n- dependency-name: Meziantou.Analyzer\n  dependency-version: 3.0.362\n  dependency-type: direct:production\n  update-type: version-update:semver-patch\n  dependency-group: dotnet-dependencies\n...\n\nSigned-off-by: dependabot[bot] <support@github.com>\nCo-authored-by: dependabot[bot] <49699333+dependabot[bot]@users.noreply.github.com>",
          "timestamp": "2026-12-25T18:03:02Z",
          "url": "https://github.com/Chris-Wolfgang/IAsyncEnumerable-Extensions/commit/03452aa267e38676df50dfdc221f2cdfa16c7241"
        },
        "date": 1798352027709,
        "tool": "customBiggerIsBetter",
        "benches": [
          {
            "name": "Mutation score (tests/Wolfgang.Extensions.IAsyncEnumerable.Legacy.Tests.Unit)",
            "value": 100,
            "unit": "%"
          },
          {
            "name": "Mutation score (tests/Wolfgang.Extensions.IAsyncEnumerable.Tests.Unit)",
            "value": 100,
            "unit": "%"
          }
        ]
      }
    ]
  }
}