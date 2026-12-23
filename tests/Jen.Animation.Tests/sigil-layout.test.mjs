import test from "node:test";
import assert from "node:assert/strict";
import { sigilGridLayout } from "../../src/Jen.App/wwwroot/sigil-layout.js";

test("Sigil gallery adapts its rows and columns on fold and unfold", () => {
    const cover = sigilGridLayout(320, 550);
    const unfolded = sigilGridLayout(680, 550);
    assert.equal(cover.columns, 2);
    assert.equal(unfolded.columns, 5);
    assert.ok(unfolded.capacity > cover.capacity);
    assert.equal(unfolded.capacity, unfolded.columns * unfolded.rows);
});

test("Sigil gallery never has an empty viewport capacity", () => {
    assert.deepEqual(sigilGridLayout(100, 20), { columns: 1, rows: 1, capacity: 1 });
});

test("Sigil gallery uses more rows when more vertical space is available", () => {
    const short = sigilGridLayout(400, 230);
    const tall = sigilGridLayout(400, 650);
    assert.equal(short.columns, tall.columns);
    assert.ok(tall.rows > short.rows);
});
