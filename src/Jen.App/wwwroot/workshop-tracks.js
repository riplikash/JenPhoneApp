function track(source, position, restingPose, delay = 0) {
    const duration = source.cyclePeriodMs;
    let elapsed = 0;
    const frames = source.frames.map(frame => {
        const offset = elapsed / duration;
        elapsed += frame.durationMs;
        return { offset, easing: "steps(1, end)", transform: position(frame) };
    });
    const rest = position(restingPose);
    frames.push({ offset: elapsed / duration, transform: rest });
    return { asset: source.asset, frames, rest, duration, delay };
}

export function tracks(map) {
    const { body, face } = map.playbackTracks;
    const bodyPose = ({ index }) =>
        `translate(${-100 * (index % body.columns) / body.columns}%, ${-100 * Math.floor(index / body.columns) / body.rows}%)`;
    const facePose = ({ expression }) => expressionTransform(map, expression);
    return [
        { ...track(body, bodyPose, { index: body.restFrame }), columns: body.columns },
        { ...track(face, facePose, { expression: face.returnTo }, face.cyclePeriodMs), columns: map.columns }
    ];
}

function expressionTransform(map, name) {
    const { x, y } = map.expressions[name];
    return `translate(${-100 * x / (map.columns * map.frameWidth)}%, ${-100 * y / (map.rows * map.frameHeight)}%)`;
}

const reactions = [
    ["crooked_grin", "laugh", "crooked_grin"],
    ["neutral", "surprised", "crooked_grin"],
    ["focused", "skeptical", "neutral"]
];

export function reaction(map, tap) {
    const poses = reactions[tap % reactions.length];
    return [...poses, map.playbackTracks.face.returnTo].map((pose, index) => ({
        transform: expressionTransform(map, pose),
        offset: [0, 0.13, 0.75, 0.91][index],
        easing: "steps(1, end)"
    }));
}
