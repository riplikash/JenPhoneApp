import test from "node:test";
import assert from "node:assert/strict";
import { readFileSync } from "node:fs";
import { tracks } from "../../src/Jen.App/wwwroot/workshop-tracks.js";

test("Workshop tracks repeat independently and return to rest", () => {
    const map = JSON.parse(readFileSync("assets/magical-workshop/jen/animations/animation-map.json"));
    const [body, face] = tracks(map);
    assert.equal(body.duration, 10000);
    assert.equal(face.duration, 6000);
    assert.equal(face.delay, 6000);
    assert.equal(body.frames.length, 19);
    assert.equal(body.frames.at(-1).offset, 0.22);
    assert.equal(body.frames.at(-1).transform, body.frames[0].transform);
    assert.deepEqual(face.frames.map(f => Math.round(f.offset * face.duration)), [0,40,70,120,150,200]);
    assert.equal(face.frames.at(-1).transform, face.rest);
});

test("Reaction_RepeatedTaps_CyclesPosesAndReleasesFace", async () => {
    const { reaction } = await import("../../src/Jen.App/wwwroot/workshop-tracks.js");
    const map = JSON.parse(readFileSync("assets/magical-workshop/jen/animations/animation-map.json"));
    const [, face] = tracks(map);
    const reactions = [0, 1, 2, 3].map(i => reaction(map, i));
    assert.deepEqual(reactions[0], reactions[3]);
    assert.equal(new Set(reactions.slice(0, 3).map(r => r[1].transform)).size, 3);
    for (const frames of reactions) {
        assert.equal(frames.at(-1).transform, face.rest);
        assert.notEqual(frames[1].transform, face.rest);
        assert.ok(frames.every(f => !f.transform.includes("NaN")));
    }
});

test("Manor room backgrounds are packaged at their stylesheet URLs", () => {
    const root = "src/Jen.App/wwwroot/";
    for (const [style, asset] of [["manor.css", "manor-atrium.webp"], ["workshop.css", "workbench.webp"]]) {
        assert.ok(readFileSync(root + style, "utf8").includes("assets/" + asset));
        const webp = readFileSync(root + "assets/" + asset);
        assert.equal(webp.subarray(0, 4).toString(), "RIFF");
        assert.equal(webp.subarray(8, 12).toString(), "WEBP");
    }
});
